/* Undo v2 insertions only. Never delete an existing/configured skill by a hardcoded SkillId list.
   A missing journal is a no-op. Any post-migration edit aborts the entire rollback for manual review. */
USE [HRK];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
-- Keep validation reads/ranges locked until deletion; admin edits cannot race the preflight.
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
IF OBJECT_ID(N'dbo.HRK_SkillTimelineMigrationConfigs',N'U') IS NULL RETURN;
IF OBJECT_ID(N'dbo.HRK_SkillTimelineMigrationPhases',N'U') IS NULL RETURN;
BEGIN TRANSACTION;
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'HRK:SkillTimelineMigration',@LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=15000;
IF @lockResult<0 THROW 51000,N'Cannot acquire timeline migration lock.',1;
DECLARE @key nvarchar(100)=N'SkillAnimationTimeline_AddMissing_v2';
IF EXISTS (SELECT c.Id,c.SkillId,c.AnimationKey,c.TotalDurationMs,c.DefaultPlaybackSpeed,c.IsActive,c.CreatedOn,c.UpdatedOn FROM dbo.HRK_SkillAnimationConfigs c JOIN dbo.HRK_SkillTimelineMigrationConfigs j ON j.Id=c.Id AND j.MigrationKey=@key EXCEPT SELECT Id,SkillId,AnimationKey,TotalDurationMs,DefaultPlaybackSpeed,IsActive,CreatedOn,UpdatedOn FROM dbo.HRK_SkillTimelineMigrationConfigs WHERE MigrationKey=@key) OR EXISTS (SELECT Id,SkillId,AnimationKey,TotalDurationMs,DefaultPlaybackSpeed,IsActive,CreatedOn,UpdatedOn FROM dbo.HRK_SkillTimelineMigrationConfigs WHERE MigrationKey=@key EXCEPT SELECT c.Id,c.SkillId,c.AnimationKey,c.TotalDurationMs,c.DefaultPlaybackSpeed,c.IsActive,c.CreatedOn,c.UpdatedOn FROM dbo.HRK_SkillAnimationConfigs c JOIN dbo.HRK_SkillTimelineMigrationConfigs j ON j.Id=c.Id AND j.MigrationKey=@key)
 OR EXISTS (SELECT p.Id,p.SkillAnimationConfigId,p.PhaseCode,p.StartAtMs,p.DurationMs,p.TriggerEventType,p.DisplayOrder,p.CreatedOn FROM dbo.HRK_SkillTimelinePhases p JOIN dbo.HRK_SkillTimelineMigrationConfigs j ON j.Id=p.SkillAnimationConfigId AND j.MigrationKey=@key EXCEPT SELECT Id,SkillAnimationConfigId,PhaseCode,StartAtMs,DurationMs,TriggerEventType,DisplayOrder,CreatedOn FROM dbo.HRK_SkillTimelineMigrationPhases WHERE MigrationKey=@key) OR EXISTS (SELECT Id,SkillAnimationConfigId,PhaseCode,StartAtMs,DurationMs,TriggerEventType,DisplayOrder,CreatedOn FROM dbo.HRK_SkillTimelineMigrationPhases WHERE MigrationKey=@key EXCEPT SELECT p.Id,p.SkillAnimationConfigId,p.PhaseCode,p.StartAtMs,p.DurationMs,p.TriggerEventType,p.DisplayOrder,p.CreatedOn FROM dbo.HRK_SkillTimelinePhases p JOIN dbo.HRK_SkillTimelineMigrationConfigs j ON j.Id=p.SkillAnimationConfigId AND j.MigrationKey=@key)
 THROW 51001,N'Timeline content changed after migration. Rollback aborted; no rows were deleted.',1;

DELETE p FROM dbo.HRK_SkillTimelinePhases p
 JOIN dbo.HRK_SkillTimelineMigrationConfigs j ON j.Id=p.SkillAnimationConfigId AND j.MigrationKey=@key;
DELETE c FROM dbo.HRK_SkillAnimationConfigs c
 JOIN dbo.HRK_SkillTimelineMigrationConfigs j ON j.Id=c.Id AND j.MigrationKey=@key;
DELETE dbo.HRK_SkillTimelineMigrationPhases WHERE MigrationKey=@key;
DELETE dbo.HRK_SkillTimelineMigrationConfigs WHERE MigrationKey=@key;
COMMIT TRANSACTION;
GO
