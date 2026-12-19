/* Add missing timelines only. Existing config/phase rows are preserved byte-for-byte.
   Rollback owns only rows recorded in the v2 migration journal. Refresh game template cache after applying.
   If the old destructive v1 was applied, recover its overwritten values from a DB backup; v2 cannot infer them. */
USE [HRK];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'HRK:SkillTimelineMigration',@LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=15000;
IF @lockResult<0 THROW 51000,N'Cannot acquire timeline migration lock.',1;
-- 1. Ensure Table Existence
IF OBJECT_ID(N'dbo.HRK_SkillAnimationConfigs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HRK_SkillAnimationConfigs
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HRK_SkillAnimationConfigs PRIMARY KEY,
        SkillId NVARCHAR(100) NOT NULL,
        AnimationKey NVARCHAR(100) NOT NULL,
        TotalDurationMs INT NOT NULL,
        DefaultPlaybackSpeed DECIMAL(5,2) NOT NULL CONSTRAINT DF_HRK_SkillAnimationConfigs_Speed DEFAULT (1),
        IsActive BIT NOT NULL CONSTRAINT DF_HRK_SkillAnimationConfigs_Active DEFAULT (1),
        CreatedOn DATETIME2 NOT NULL CONSTRAINT DF_HRK_SkillAnimationConfigs_Created DEFAULT SYSUTCDATETIME(),
        UpdatedOn DATETIME2 NOT NULL CONSTRAINT DF_HRK_SkillAnimationConfigs_Updated DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_HRK_SkillAnimationConfigs_Skill UNIQUE (SkillId),
        CONSTRAINT FK_HRK_SkillAnimationConfigs_Skill FOREIGN KEY (SkillId)
            REFERENCES dbo.HRK_SkillTemplates(Id) ON DELETE CASCADE,
        CONSTRAINT CHK_HRK_SkillAnimationConfigs_Duration CHECK (TotalDurationMs > 0),
        CONSTRAINT CHK_HRK_SkillAnimationConfigs_Speed CHECK (DefaultPlaybackSpeed > 0)
    );
END;

IF OBJECT_ID(N'dbo.HRK_SkillTimelinePhases', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HRK_SkillTimelinePhases
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HRK_SkillTimelinePhases PRIMARY KEY,
        SkillAnimationConfigId INT NOT NULL,
        PhaseCode NVARCHAR(30) NOT NULL,
        StartAtMs INT NOT NULL,
        DurationMs INT NOT NULL,
        TriggerEventType NVARCHAR(40) NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_HRK_SkillTimelinePhases_Order DEFAULT (0),
        CreatedOn DATETIME2 NOT NULL CONSTRAINT DF_HRK_SkillTimelinePhases_Created DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_HRK_SkillTimelinePhases_Config FOREIGN KEY (SkillAnimationConfigId)
            REFERENCES dbo.HRK_SkillAnimationConfigs(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_HRK_SkillTimelinePhases_Phase UNIQUE (SkillAnimationConfigId, PhaseCode),
        CONSTRAINT CHK_HRK_SkillTimelinePhases_Start CHECK (StartAtMs >= 0),
        CONSTRAINT CHK_HRK_SkillTimelinePhases_Duration CHECK (DurationMs >= 0)
    );
END;


-- Only rows created by this migration are owned by its rollback. Existing content is never updated.
IF OBJECT_ID(N'dbo.HRK_SkillTimelineMigrationConfigs', N'U') IS NULL
CREATE TABLE dbo.HRK_SkillTimelineMigrationConfigs (
 MigrationKey nvarchar(100) NOT NULL, Id int NOT NULL, SkillId nvarchar(100) NOT NULL,
 AnimationKey nvarchar(100) NOT NULL, TotalDurationMs int NOT NULL, DefaultPlaybackSpeed decimal(5,2) NOT NULL,
 IsActive bit NOT NULL, CreatedOn datetime2 NOT NULL, UpdatedOn datetime2 NOT NULL,
 CONSTRAINT PK_HRK_SkillTimelineMigrationConfigs PRIMARY KEY(MigrationKey, Id));
IF OBJECT_ID(N'dbo.HRK_SkillTimelineMigrationPhases', N'U') IS NULL
CREATE TABLE dbo.HRK_SkillTimelineMigrationPhases (
 MigrationKey nvarchar(100) NOT NULL, Id bigint NOT NULL, SkillAnimationConfigId int NOT NULL,
 PhaseCode nvarchar(30) NOT NULL, StartAtMs int NOT NULL, DurationMs int NOT NULL,
 TriggerEventType nvarchar(40) NULL, DisplayOrder int NOT NULL, CreatedOn datetime2 NOT NULL,
 CONSTRAINT PK_HRK_SkillTimelineMigrationPhases PRIMARY KEY(MigrationKey, Id));
DECLARE @MigrationKey nvarchar(100) = N'SkillAnimationTimeline_AddMissing_v2';
DECLARE @Inserted TABLE (Id int PRIMARY KEY, SkillId nvarchar(100));
DECLARE @NewSkillTimelines TABLE (
 SkillId nvarchar(100) NOT NULL PRIMARY KEY, AnimationKey nvarchar(100) NOT NULL,
 Phase1Ms int NOT NULL, Phase2Ms int NOT NULL, Phase3Ms int NOT NULL);
INSERT INTO @NewSkillTimelines (SkillId, AnimationKey, Phase1Ms, Phase2Ms, Phase3Ms) VALUES
-- Existing configs are deliberately preserved, including all custom phases.
(N'CHUAN_MEN_BASIC', N'chuan-men-basic', 250, 350, 200),
(N'HAI_BUG_SLASH', N'hai-bug-slash', 350, 600, 350),
-- Refined & Base Kits
(N'THANH_THAI_DISRESPECTFUL_SWEEP', N'thanh-thai-sweep', 400, 800, 800),
(N'THANH_THAI_CRIMSON_BROOM_LIGHTNING', N'thanh-thai-lightning', 600, 1800, 800),
(N'PRIME_SHIELD_WARRANTY',                 N'prime-shield-warranty', 800, 800, 400),
(N'PRIME_FORTRESS_CHARGE',                 N'prime-fortress-charge', 900, 1550, 750),
(N'SIBA_ANGEL_GENTLE_WING',                N'siba-angel-gentle-wing',                400,  500, 400),
(N'SIBA_CELESTIAL_PROTECTION',             N'siba-celestial-protection',             500, 1100, 600),
(N'HAI_LAST_LAUGH',                        N'hai-last-laugh',                        650, 1350, 800),

-- 5 Legendary Heroes
(N'KIET_MAI_XEO_BASIC',                    N'kiet-mai-xeo-basic',                    250,  350, 250),
(N'KIET_MAI_XEO_ENERGY',                   N'kiet-mai-xeo-energy',                   600, 1200, 800),
(N'TRUONG_KIET_GRADUATION_BASIC',          N'truong-kiet-graduation-basic', 300, 600, 400),
(N'TRUONG_KIET_GRADUATION_ENERGY',         N'truong-kiet-graduation-energy',         600, 1100, 700),
(N'QUOC_NHAN_GRADUATION_BASIC',            N'quoc-nhan-graduation-basic', 300, 600, 400),
(N'QUOC_NHAN_GRADUATION_ENERGY',           N'quoc-nhan-graduation-energy',           600, 1100, 700),
(N'LONG_LE_CAT_SCRATCH_BASIC',             N'long-le-cat-scratch-basic',             300,  450, 300),
(N'LONG_LE_CAT_COMPANIONS',                N'long-le-cat-companions',                600, 1200, 800),
(N'QUOC_NHAN_RUN_NOW_BASIC',               N'quoc-nhan-run-now-basic', 300, 600, 400),
(N'QUOC_NHAN_RUN_NOW_ENERGY',              N'quoc-nhan-run-now-energy',              600, 1100, 700),

-- 5 Epic Heroes
(N'KIET_BAC_SI_BASIC',                     N'kiet-bac-si-basic',                     250,  400, 250),
(N'KIET_BAC_SI_EMERGENCY_PROTOCOL',        N'kiet-bac-si-emergency-protocol', 450, 500, 1450),
(N'TRUONG_KIET_CHU_MO_BASIC',              N'truong-kiet-chu-mo-basic',              250,  350, 250),
(N'TRUONG_KIET_SOUL_KISS',                 N'truong-kiet-soul-kiss', 350, 400, 1550),
(N'TIEN_DUNG_TONG_DAI_BASIC',              N'tien-dung-tong-dai-basic',              250,  400, 250),
(N'TIEN_DUNG_EMERGENCY_CONFERENCE',        N'tien-dung-emergency-conference', 450, 350, 1500),
(N'QUOC_NHAN_GIA_DIEN_BASIC',              N'quoc-nhan-gia-dien-basic',              250,  350, 250),
(N'QUOC_NHAN_NIGHT_PHANTOMS',              N'quoc-nhan-night-phantoms', 350, 500, 1550),
(N'CAU_VANG_MAT_LANH_BASIC',               N'cau-vang-mat-lanh-basic',               250,  400, 250),
(N'CAU_VANG_CALM_GUARD',                   N'cau-vang-calm-guard', 350, 450, 1500),

-- 6 Rare Heroes
(N'TRONG_CHUA_NO_BASIC',                   N'trong-chua-no-basic',                   250,  350, 250),
(N'TRONG_CHUA_NO_THREE_SECONDS',           N'trong-chua-no-three-seconds', 350, 500, 1550),
(N'QUANG_VINH_THCS_BASIC',                 N'quang-vinh-thcs-basic',                 250,  350, 250),
(N'QUANG_VINH_THCS_HONOR_BARRIER',         N'quang-vinh-thcs-honor-barrier', 400, 450, 1350),
(N'NGUYEN_XAM_LON_BASIC',                  N'nguyen-xam-lon-basic',                  250,  350, 250),
(N'NGUYEN_XAM_LON_BOSS_ENTERS',            N'nguyen-xam-lon-boss-enters', 350, 350, 1600),
(N'TIEN_DUNG_XUAN_BASIC',                  N'tien-dung-xuan-basic',                  250,  350, 250),
(N'TIEN_DUNG_XUAN_TEN_THOUSAND_GLYPHS',    N'tien-dung-xuan-ten-thousand-glyphs', 500, 450, 1450),
(N'VAN_TRONG_DIEN_VANG_BASIC',             N'van-trong-dien-vang-basic',             250,  350, 250),
(N'VAN_TRONG_DIEN_VANG_CHAIN_LIGHTNING',   N'van-trong-dien-vang-chain-lightning', 200, 200, 1900),
(N'TUONG_LONG_CAP_3_BASIC',                N'tuong-long-cap-3-basic',                250,  350, 250),
(N'TUONG_LONG_CAP_3_CLASS_BELL',           N'tuong-long-cap-3-class-bell', 350, 700, 1150);


INSERT dbo.HRK_SkillAnimationConfigs (SkillId, AnimationKey, TotalDurationMs)
OUTPUT inserted.Id, inserted.SkillId INTO @Inserted
SELECT s.SkillId, s.AnimationKey, s.Phase1Ms+s.Phase2Ms+s.Phase3Ms
FROM @NewSkillTimelines s
JOIN dbo.HRK_SkillTemplates t ON t.Id=s.SkillId
WHERE NOT EXISTS (SELECT 1 FROM dbo.HRK_SkillAnimationConfigs c WITH (UPDLOCK,HOLDLOCK) WHERE c.SkillId=s.SkillId);

-- Seed phases only for configs inserted above, never into an existing custom timeline.
INSERT dbo.HRK_SkillTimelinePhases
 (SkillAnimationConfigId,PhaseCode,StartAtMs,DurationMs,TriggerEventType,DisplayOrder)
SELECT i.Id,p.PhaseCode,p.StartAtMs,p.DurationMs,p.TriggerEventType,p.DisplayOrder
FROM @Inserted i JOIN @NewSkillTimelines s ON s.SkillId=i.SkillId
CROSS APPLY (VALUES
 (N'CAST',0,s.Phase1Ms,N'SKILL_CAST',1),
 (N'IMPACT',s.Phase1Ms,s.Phase2Ms,N'DAMAGE',2),
 (N'STATUS',s.Phase1Ms+s.Phase2Ms,0,N'STATUS_APPLIED',3),
 (N'RECOVERY',s.Phase1Ms+s.Phase2Ms,s.Phase3Ms,N'SKILL_COMPLETED',4)
) p(PhaseCode,StartAtMs,DurationMs,TriggerEventType,DisplayOrder);

INSERT dbo.HRK_SkillTimelineMigrationConfigs
SELECT @MigrationKey,c.Id,c.SkillId,c.AnimationKey,c.TotalDurationMs,c.DefaultPlaybackSpeed,c.IsActive,c.CreatedOn,c.UpdatedOn
FROM dbo.HRK_SkillAnimationConfigs c JOIN @Inserted i ON i.Id=c.Id;
INSERT dbo.HRK_SkillTimelineMigrationPhases
SELECT @MigrationKey,p.Id,p.SkillAnimationConfigId,p.PhaseCode,p.StartAtMs,p.DurationMs,p.TriggerEventType,p.DisplayOrder,p.CreatedOn
FROM dbo.HRK_SkillTimelinePhases p JOIN @Inserted i ON i.Id=p.SkillAnimationConfigId;

IF EXISTS (SELECT 1 FROM dbo.HRK_SkillTimelinePhases p JOIN @Inserted i ON i.Id=p.SkillAnimationConfigId
 JOIN dbo.HRK_SkillAnimationConfigs c ON c.Id=i.Id WHERE p.StartAtMs+p.DurationMs>c.TotalDurationMs)
 THROW 51000,N'A seeded phase exceeds the configured duration.',1;

SELECT COUNT(*) AS InsertedConfigCount FROM @Inserted;
COMMIT TRANSACTION;
GO
