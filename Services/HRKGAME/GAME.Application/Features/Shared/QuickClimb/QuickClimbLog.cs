using GAME.Application.DTOs;
using GAME.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GAME.Application.Features.Shared.QuickClimb;

internal static class QuickClimbLog
{
    internal static void QuickClimbJobStarted(this ILogger logger, QuickClimbJobStatusDto job, string userId, long? createdPlayerId)
    {
        logger.Log(createdPlayerId.HasValue ? LogLevel.Information : LogLevel.Debug,
            "{EventName}: JobId={JobId}, UserId={UserId}, PlayerId={PlayerId}, Status={Status}, TargetFloor={TargetFloor}, DailyRunNumber={DailyRunNumber}",
            createdPlayerId.HasValue ? "QuickClimbJobCreated" : "QuickClimbJobReused",
            job.JobId, userId, createdPlayerId, job.Status, job.TargetFloor, job.DailyRunNumber);
    }

    internal static void QuickClimbFloorProcessed(this ILogger logger, string jobId, long playerId, int floor,
        QuickClimbFloorLogDto floorLog, double durationMs, Guid messageId)
    {
        logger.LogDebug("{EventName}: JobId={JobId}, PlayerId={PlayerId}, Floor={Floor}, Result={Result}, TotalTurns={TotalTurns}, DurationMs={DurationMs}, MessageId={MessageId}",
            nameof(QuickClimbFloorProcessed), jobId, playerId, floor, floorLog.IsVictory ? "VICTORY" : "DEFEAT",
            floorLog.TotalTurns, durationMs, messageId);
    }

    internal static void QuickClimbEnded(this ILogger logger, HrkTowerQuickClimbJob job, Guid messageId)
    {
        logger.LogInformation("{EventName}: JobId={JobId}, PlayerId={PlayerId}, Status={Status}, ClearedFloorsCount={ClearedFloorsCount}, TargetFloor={TargetFloor}, StopReason={StopReason}, MessageId={MessageId}",
            nameof(QuickClimbEnded), job.JobId, job.PlayerId, job.Status, job.ClearedFloorsCount, job.TargetFloor, job.StopReason, messageId);
    }

    internal static void QuickClimbFloorFailed(this ILogger logger, Exception exception, Guid messageId, string jobId, int floor)
    {
        logger.LogError(exception, "{EventName}: Quick climb message {MessageId} failed for job {JobId} at floor {Floor}.",
            nameof(QuickClimbFloorFailed), messageId, jobId, floor);
    }
}
