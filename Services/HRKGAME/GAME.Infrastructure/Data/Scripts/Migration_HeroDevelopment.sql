-- Run on the GAME database (HRK). Safe to run again; existing balance settings are preserved.
-- Requires existing HRK_Players and HRK_PlayerHeroes tables.
-- Historical paid investment cannot be inferred from levels earned through combat.
-- No investment is invented or backfilled for existing heroes.
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.HRK_HeroResetConfigs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HRK_HeroResetConfigs (
        Id int NOT NULL CONSTRAINT PK_HRK_HeroResetConfigs PRIMARY KEY,
        IsEnabled bit NOT NULL,
        GoldRefundPercent decimal(5,2) NOT NULL,
        MaterialRefundPercent decimal(5,2) NOT NULL,
        GoldFee bigint NOT NULL,
        CONSTRAINT CK_HeroResetConfig_Values CHECK (Id=1 AND GoldRefundPercent BETWEEN 0 AND 100 AND MaterialRefundPercent BETWEEN 0 AND 100 AND GoldFee>=0)
    );
END;
IF NOT EXISTS (SELECT 1 FROM dbo.HRK_HeroResetConfigs WHERE Id=1)
    INSERT dbo.HRK_HeroResetConfigs (Id,IsEnabled,GoldRefundPercent,MaterialRefundPercent,GoldFee)
    VALUES (1,1,100,100,0);

IF OBJECT_ID(N'dbo.HRK_PlayerHeroDevelopmentHistories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HRK_PlayerHeroDevelopmentHistories (
        Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_HRK_PlayerHeroDevelopmentHistories PRIMARY KEY,
        PlayerId bigint NOT NULL,
        PlayerHeroId bigint NOT NULL,
        RequestId uniqueidentifier NOT NULL,
        Operation nvarchar(16) NOT NULL,
        RequestHash nvarchar(64) NOT NULL,
        OldLevel int NOT NULL,
        NewLevel int NOT NULL,
        OldExp int NOT NULL,
        NewExp int NOT NULL,
        OldPower int NOT NULL,
        NewPower int NOT NULL,
        SettledByHistoryId bigint NULL,
        CreatedOn datetime2 NOT NULL,
        CONSTRAINT FK_HeroDevelopment_Player FOREIGN KEY (PlayerId) REFERENCES dbo.HRK_Players(Id),
        CONSTRAINT FK_HeroDevelopment_Hero FOREIGN KEY (PlayerHeroId) REFERENCES dbo.HRK_PlayerHeroes(Id),
        CONSTRAINT FK_HeroDevelopment_Settlement FOREIGN KEY (SettledByHistoryId) REFERENCES dbo.HRK_PlayerHeroDevelopmentHistories(Id)
    );
    CREATE UNIQUE INDEX IX_HeroDevelopment_Request ON dbo.HRK_PlayerHeroDevelopmentHistories(PlayerId,RequestId);
    CREATE INDEX IX_HeroDevelopment_Unsettled ON dbo.HRK_PlayerHeroDevelopmentHistories(PlayerHeroId,Operation,SettledByHistoryId);
END;

IF OBJECT_ID(N'dbo.HRK_PlayerHeroDevelopmentResources', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HRK_PlayerHeroDevelopmentResources (
        Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_HRK_PlayerHeroDevelopmentResources PRIMARY KEY,
        HistoryId bigint NOT NULL,
        ResourceCode nvarchar(32) NOT NULL,
        Kind nvarchar(16) NOT NULL,
        Amount bigint NOT NULL,
        CONSTRAINT FK_HeroDevelopmentResource_History FOREIGN KEY (HistoryId) REFERENCES dbo.HRK_PlayerHeroDevelopmentHistories(Id),
        CONSTRAINT CK_HeroDevelopmentResource_Values CHECK (Amount>=0 AND ResourceCode IN ('GOLD','UPGRADE_MATERIAL') AND Kind IN ('SPEND','REFUND','FEE'))
    );
    CREATE UNIQUE INDEX IX_HeroDevelopmentResource_Line ON dbo.HRK_PlayerHeroDevelopmentResources(HistoryId,ResourceCode,Kind);
END;
COMMIT TRANSACTION;
