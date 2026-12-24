using GAME.Application.DTOs;
using GAME.Application.Features.Shared.QuickClimb;
using GAME.Domain.Entities;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Extensions.Logging;
using Xunit;

namespace GAME.Domain.Tests;

public sealed class QuickClimbLoggingTests
{
    [Fact]
    public void QuickClimbLogs_KeepStructuredNamesAndLevels()
    {
        var sink = new CapturingSink();
        using var serilog = new LoggerConfiguration().MinimumLevel.Debug().WriteTo.Sink(sink).CreateLogger();
        using var factory = new SerilogLoggerFactory(serilog);
        var logger = factory.CreateLogger<QuickClimbLoggingTests>();
        const string jobId = "quick-climb-job";
        var messageId = Guid.NewGuid();
        var status = new QuickClimbJobStatusDto { JobId = jobId, DailyRunNumber = 2 };
        var error = new InvalidOperationException("Processing failed");

        logger.QuickClimbJobStarted(status, "owner", 42L);
        logger.QuickClimbJobStarted(status, "owner", null);
        logger.QuickClimbFloorProcessed(jobId, 42L, 3, new QuickClimbFloorLogDto { IsVictory = true }, 12.5, messageId);
        logger.QuickClimbEnded(new HrkTowerQuickClimbJob { JobId = jobId, Status = "COMPLETED" }, messageId);
        logger.QuickClimbFloorFailed(error, messageId, jobId, 3);

        Assert.Collection(sink.Events,
            entry => AssertEvent(entry, "QuickClimbJobCreated", LogEventLevel.Information),
            entry => AssertEvent(entry, "QuickClimbJobReused", LogEventLevel.Debug),
            entry => AssertEvent(entry, "QuickClimbFloorProcessed", LogEventLevel.Debug),
            entry => AssertEvent(entry, "QuickClimbEnded", LogEventLevel.Information),
            entry => AssertEvent(entry, "QuickClimbFloorFailed", LogEventLevel.Error));
        Assert.All(sink.Events, entry => Assert.Equal(jobId, Value(entry, "JobId")));
        Assert.Null(Value(sink.Events[1], "PlayerId"));
        Assert.Equal(12.5, Value(sink.Events[2], "DurationMs"));
        Assert.Equal(messageId, Value(sink.Events[3], "MessageId"));
        Assert.Same(error, sink.Events[4].Exception);
    }

    private static void AssertEvent(LogEvent entry, string name, LogEventLevel level)
    {
        Assert.Equal(name, Value(entry, "EventName"));
        Assert.Equal(level, entry.Level);
    }

    private static object? Value(LogEvent entry, string key) => Assert.IsType<ScalarValue>(entry.Properties[key]).Value;

    private sealed class CapturingSink : ILogEventSink
    {
        public List<LogEvent> Events { get; } = [];

        public void Emit(LogEvent logEvent) => Events.Add(logEvent);
    }
}
