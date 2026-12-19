/*
  Skill icon mapping audited on 2026-12-19.
  Apply to the selected GAME database after the hero/skill seed scripts.
  Only the 28 PNGs present in HrkUi/src/assets are mapped here.
  The 25 uncreated icons remain unchanged; see docs/skill-icons-remaining-prompts.md.
  No USE statement: this script cannot switch the caller's database.
  Safe to rerun. Only ImagePath and UpdatedOn of existing, changed rows are written.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.HRK_SkillTemplates', N'U') IS NULL
    THROW 51120, 'Missing dbo.HRK_SkillTemplates in the selected GAME database.', 1;

DECLARE @IconMap TABLE (
    SkillId nvarchar(100) NOT NULL PRIMARY KEY,
    ImagePath nvarchar(255) NOT NULL
);
INSERT INTO @IconMap (SkillId, ImagePath) VALUES
    (N'NORMAL_ATTACK', N'images/dcs-game/skills/normal-attack.png'),
    (N'HEAVENLY_JUDGMENT', N'images/dcs-game/skills/heavenly-judgment.png'),
    (N'VAX_A_MILLION_SANITZATION', N'images/dcs-game/skills/vax-a-million-sanitzation.png'),
    (N'CHUAN_MEN_BASIC', N'images/dcs-game/skills/chuan-men-basic.png'),
    (N'RICARDO_MILOS', N'images/dcs-game/skills/ricardo-milos.png'),
    (N'RANDOM_KNOWLEDGE_DROP', N'images/dcs-game/skills/random-knowledge-drop.png'),
    (N'DARK_KNOWLEDGE_SHIELD_CONVERSION', N'images/dcs-game/skills/dark-knowledge-shield-conversion.png'),
    (N'TACTICAL_AIR_STRIKE', N'images/dcs-game/skills/tactical-air-strike.png'),
    (N'DOI_NGOI_DAU_DOC', N'images/dcs-game/skills/doi-ngoi-dau-doc.png'),
    (N'FATAL_ALL_IN_DIRECTIVE', N'images/dcs-game/skills/fatal-all-in-directive.png'),
    (N'BASIC_RANDOM_HEAL', N'images/dcs-game/skills/basic-random-heal.png'),
    (N'WINTER_NIGHT_BLESSINGS', N'images/dcs-game/skills/winter-night-blessings.png'),
    (N'DEADLIFT_DIA_CHAN', N'images/dcs-game/skills/deadlift-dia-chan.png'),
    (N'HAI_BUG_SLASH', N'images/dcs-game/skills/hai-bug-slash.png'),
    (N'HAI_LAST_LAUGH', N'images/dcs-game/skills/hai-last-laugh.png'),
    (N'THANH_THAI_CRIMSON_BROOM_LIGHTNING', N'images/dcs-game/skills/thanh-thai-crimson-broom-lightning.png'),
    (N'KIET_BAC_SI_BASIC', N'images/dcs-game/skills/kiet-bac-si-basic.png'),
    (N'KIET_BAC_SI_EMERGENCY_PROTOCOL', N'images/dcs-game/skills/kiet-bac-si-emergency-protocol.png'),
    (N'TRUONG_KIET_CHU_MO_BASIC', N'images/dcs-game/skills/truong-kiet-chu-mo-basic.png'),
    (N'TIEN_DUNG_EMERGENCY_CONFERENCE', N'images/dcs-game/skills/tien-dung-emergency-conference.png'),
    (N'QUOC_NHAN_GIA_DIEN_BASIC', N'images/dcs-game/skills/quoc-nhan-gia-dien-basic.png'),
    (N'QUOC_NHAN_NIGHT_PHANTOMS', N'images/dcs-game/skills/quoc-nhan-night-phantoms.png'),
    (N'CAU_VANG_MAT_LANH_BASIC', N'images/dcs-game/skills/cau-vang-mat-lanh-basic.png'),
    (N'CAU_VANG_CALM_GUARD', N'images/dcs-game/skills/cau-vang-calm-guard.png'),
    (N'KIET_MAI_XEO_BASIC', N'images/dcs-game/skills/kiet-mai-xeo-basic.png'),
    (N'KIET_MAI_XEO_ENERGY', N'images/dcs-game/skills/kiet-mai-xeo-energy.png'),
    (N'LONG_LE_CAT_SCRATCH_BASIC', N'images/dcs-game/skills/long-le-cat/cat-scratch.png'),
    (N'LONG_LE_CAT_COMPANIONS', N'images/dcs-game/skills/long-le-cat/cat-companions.png');

DECLARE @Changed TABLE (SkillId nvarchar(100) NOT NULL PRIMARY KEY);
BEGIN TRY
    BEGIN TRANSACTION;
    UPDATE skill
       SET ImagePath = mapping.ImagePath,
           UpdatedOn = SYSUTCDATETIME()
    OUTPUT INSERTED.Id INTO @Changed (SkillId)
      FROM dbo.HRK_SkillTemplates AS skill
      INNER JOIN @IconMap AS mapping ON mapping.SkillId = skill.Id
     WHERE ISNULL(skill.ImagePath, N'') COLLATE Latin1_General_100_BIN2
        <> mapping.ImagePath COLLATE Latin1_General_100_BIN2;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT DB_NAME() AS DatabaseName,
       (SELECT COUNT(*) FROM @IconMap) AS AvailableIconCount,
       (SELECT COUNT(*) FROM @Changed) AS ChangedSkillCount,
       (SELECT COUNT(*) FROM @IconMap AS m
         WHERE NOT EXISTS (SELECT 1 FROM dbo.HRK_SkillTemplates AS s WHERE s.Id = m.SkillId)) AS MissingSkillCount;
