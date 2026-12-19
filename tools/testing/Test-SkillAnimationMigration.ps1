param([string]$ConnectionString = $env:HRK_GAME_SQL_TEST_CONNECTION)
# Runs only in a new HRK_VfxMigrationTest_<GUID> database; never applies SQL to the supplied database.
$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($ConnectionString)) { throw 'Set HRK_GAME_SQL_TEST_CONNECTION or pass -ConnectionString for a SQL Server login allowed to create fixture databases.' }
function Get-HrkConnection([string]$database) {
    $builder=[System.Data.SqlClient.SqlConnectionStringBuilder]::new($ConnectionString)
    $builder['Initial Catalog']=$database
    $builder['Connect Timeout']=10
    return [System.Data.SqlClient.SqlConnection]::new($builder.ConnectionString)
}
$testDb = 'HRK_VfxMigrationTest_' + [Guid]::NewGuid().ToString('N')
if ($testDb -notmatch '^HRK_VfxMigrationTest_[a-f0-9]{32}$') { throw 'Invalid fixture database name.' }
$master = Get-HrkConnection 'master'
$master.Open()
function Exec-Sql([System.Data.SqlClient.SqlConnection]$connection, [string]$sql) {
    $cmd=$connection.CreateCommand(); $cmd.CommandTimeout=90; $cmd.CommandText=$sql
    try { return $cmd.ExecuteScalar() } finally { $cmd.Dispose() }
}
function Assert-Count([string]$sql,[int]$expected,[string]$label) {
    $actual=Exec-Sql $script:fixture $sql
    if ($actual -ne $expected) { throw "$label expected $expected, got $actual" }
    Write-Output "PASS: $label"
}
$scriptDir=Join-Path $PSScriptRoot '../../Services/HRKGAME/GAME.Infrastructure/Data/Scripts'
$migration=[IO.File]::ReadAllText((Join-Path $scriptDir 'Migration_SkillAnimationTimeline_AddMissing.sql'))
$rollback=[IO.File]::ReadAllText((Join-Path $scriptDir 'Migration_SkillAnimationTimeline_AddMissing_Rollback.sql'))
function Run-Batches([string]$sql) {
    $sql=$sql.Replace('USE [HRK];',"USE [$testDb];")
    foreach($batch in [regex]::Split($sql,'(?m)^GO\s*$')) {
        if (-not [string]::IsNullOrWhiteSpace($batch)) { [void](Exec-Sql $script:fixture $batch) }
    }
}
try {
    [void](Exec-Sql $master "CREATE DATABASE [$testDb]")
    $script:fixture=Get-HrkConnection $testDb
    $script:fixture.Open()
    [void](Exec-Sql $script:fixture 'CREATE TABLE dbo.HRK_SkillTemplates (Id nvarchar(100) NOT NULL PRIMARY KEY)')
    $definitions=$migration.Substring($migration.IndexOf('INSERT INTO @NewSkillTimelines'))
    $definitions=$definitions.Substring(0,$definitions.IndexOf('INSERT dbo.HRK_SkillAnimationConfigs'))
    $skillIds=[regex]::Matches($definitions,"\(N'([A-Z][A-Z_0-9]+)',") | ForEach-Object {$_.Groups[1].Value} | Sort-Object -Unique
    foreach($id in $skillIds) { [void](Exec-Sql $script:fixture "INSERT dbo.HRK_SkillTemplates VALUES (N'$id')") }
    $ddlStart=$migration.IndexOf('-- 1. Ensure Table Existence')
    $ddlEnd=$migration.IndexOf('-- Only rows created')
    [void](Exec-Sql $script:fixture $migration.Substring($ddlStart,$ddlEnd-$ddlStart))
    [void](Exec-Sql $script:fixture @'
INSERT dbo.HRK_SkillAnimationConfigs (SkillId,AnimationKey,TotalDurationMs,DefaultPlaybackSpeed)
VALUES (N'THANH_THAI_DISRESPECTFUL_SWEEP',N'custom-sweep',2000,1.25),
 (N'THANH_THAI_CRIMSON_BROOM_LIGHTNING',N'custom-lightning',3200,1),
 (N'PRIME_SHIELD_WARRANTY',N'custom-prime-basic',2000,1),
 (N'PRIME_FORTRESS_CHARGE',N'custom-prime-ult',3200,1);
INSERT dbo.HRK_SkillTimelinePhases (SkillAnimationConfigId,PhaseCode,StartAtMs,DurationMs,TriggerEventType,DisplayOrder)
SELECT Id,N'CUSTOM_RETURN',TotalDurationMs-300,300,N'CUSTOM_EVENT',10 FROM dbo.HRK_SkillAnimationConfigs;
'@)
    Run-Batches $migration
    Assert-Count 'SELECT COUNT(*) FROM dbo.HRK_SkillAnimationConfigs' $skillIds.Count 'all missing configs inserted'
    Assert-Count "SELECT COUNT(*) FROM dbo.HRK_SkillAnimationConfigs WHERE AnimationKey LIKE 'custom-%'" 4 'existing custom configs preserved'
    Assert-Count "SELECT COUNT(*) FROM dbo.HRK_SkillTimelinePhases WHERE PhaseCode='CUSTOM_RETURN'" 4 'existing phases preserved'
    Assert-Count "SELECT COUNT(*) FROM dbo.HRK_SkillTimelinePhases p JOIN dbo.HRK_SkillAnimationConfigs c ON c.Id=p.SkillAnimationConfigId WHERE c.AnimationKey LIKE 'custom-%'" 4 'no generic phases added to existing timelines'
    Assert-Count "SELECT COUNT(*) FROM dbo.HRK_SkillAnimationConfigs WHERE SkillId='THANH_THAI_DISRESPECTFUL_SWEEP' AND TotalDurationMs=2000 AND DefaultPlaybackSpeed=1.25" 1 'custom timing and playback speed unchanged'
    $newCount=$skillIds.Count-4
    Assert-Count 'SELECT COUNT(*) FROM dbo.HRK_SkillTimelineMigrationConfigs' $newCount 'journal owns insertions only'
    Run-Batches $migration
    Assert-Count 'SELECT COUNT(*) FROM dbo.HRK_SkillTimelineMigrationConfigs' $newCount 'reapply is idempotent'
    Assert-Count 'SELECT COUNT(*) FROM dbo.HRK_SkillTimelinePhases p JOIN dbo.HRK_SkillAnimationConfigs c ON c.Id=p.SkillAnimationConfigId WHERE p.StartAtMs+p.DurationMs>c.TotalDurationMs' 0 'all phases fit duration'
    [void](Exec-Sql $script:fixture "UPDATE dbo.HRK_SkillAnimationConfigs SET DefaultPlaybackSpeed=1.5 WHERE SkillId='CHUAN_MEN_BASIC'")
    $rejected=$false
    try {Run-Batches $rollback} catch {if($_.Exception.GetBaseException().Message -match 'changed after migration'){$rejected=$true}else{throw}}
    if(!$rejected){throw 'Rollback failed to reject admin edit'}
    Assert-Count 'SELECT COUNT(*) FROM dbo.HRK_SkillAnimationConfigs' $skillIds.Count 'conflict leaves all configs intact'
    [void](Exec-Sql $script:fixture "UPDATE dbo.HRK_SkillAnimationConfigs SET DefaultPlaybackSpeed=1 WHERE SkillId='CHUAN_MEN_BASIC'")
    Run-Batches $rollback
    Assert-Count 'SELECT COUNT(*) FROM dbo.HRK_SkillAnimationConfigs' 4 'rollback preserves preexisting configs'
    Assert-Count 'SELECT COUNT(*) FROM dbo.HRK_SkillTimelinePhases' 4 'rollback preserves preexisting phases'
    Assert-Count 'SELECT COUNT(*) FROM dbo.HRK_SkillTimelineMigrationConfigs' 0 'rollback clears its journal'
    Run-Batches $rollback
    Assert-Count 'SELECT COUNT(*) FROM dbo.HRK_SkillAnimationConfigs' 4 'repeated rollback is a no-op'
} finally {
    if($script:fixture){$script:fixture.Dispose()}
    [System.Data.SqlClient.SqlConnection]::ClearAllPools()
    if($testDb -notmatch '^HRK_VfxMigrationTest_[a-f0-9]{32}$'){throw 'Refusing to drop unexpected database'}
    [void](Exec-Sql $master "IF DB_ID(N'$testDb') IS NOT NULL BEGIN ALTER DATABASE [$testDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$testDb]; END")
    $master.Dispose()
}
