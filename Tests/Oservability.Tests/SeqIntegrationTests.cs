using System.Collections.Concurrent;
using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Oservability;
using Xunit;

namespace Oservability.Tests;

[Collection("Docker")]
public class SeqIntegrationTests
{
    [Fact]
    public async Task SeqFilter_ExcludesOnlyNamedEventsBelowWarningAndLeavesConsoleUnchanged()
    {
        var batches = new ConcurrentQueue<string>();
        var receiverBuilder = WebApplication.CreateBuilder();
        receiverBuilder.WebHost.UseUrls("http://127.0.0.1:0");
        receiverBuilder.Logging.ClearProviders();
        receiverBuilder.Services.AddRequestDecompression();
        await using var receiver = receiverBuilder.Build();
        receiver.UseRequestDecompression();
        receiver.MapPost("/{**path}", async (HttpRequest request) =>
        {
            using var reader = new StreamReader(request.Body);
            batches.Enqueue(await reader.ReadToEndAsync(request.HttpContext.RequestAborted));
            return Results.Ok(new { });
        });
        await receiver.StartAsync();

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration["Seq:ServerUrl"] = receiver.Urls.Single();
        builder.Configuration["Observability:Seq:ExcludeBelowWarning:0"] = "ApiStarted";
        builder.Configuration["Serilog:MinimumLevel:Default"] = "Debug";
        builder.AddHrkObservability("SeqFilterTest");

        using var console = new StringWriter();
        var originalOut = Console.Out;
        Console.SetOut(console);
        try
        {
            // Disposing the host flushes the Serilog Seq batch before assertions.
            await using var app = builder.Build();
            await app.StartAsync();
            var logger = app.Services.GetRequiredService<ILogger<SeqIntegrationTests>>();
            logger.LogDebug("{EventName}: filter-debug-marker", "ApiStarted");
            logger.LogInformation("{EventName}: filter-info-marker", "ApiStarted");
            logger.LogWarning("{EventName}: keep-warning-marker", "ApiStarted");
            logger.LogInformation("{EventName}: keep-milestone-marker", "ApiEnded");
            logger.LogInformation("keep-unnamed-marker");
            await app.StopAsync();
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        var sent = string.Join('\n', batches);
        Assert.DoesNotContain("filter-debug-marker", sent);
        Assert.DoesNotContain("filter-info-marker", sent);
        Assert.Contains("keep-warning-marker", sent);
        Assert.Contains("keep-milestone-marker", sent);
        Assert.Contains("keep-unnamed-marker", sent);
        Assert.Contains("filter-debug-marker", console.ToString());
        Assert.Contains("filter-info-marker", console.ToString());
    }

    [DockerFact]
    public async Task HostLogger_SendsStructuredTraceAndCorrelationToSeqWithoutQueryTokens()
    {
        // Authentication is disabled only for this disposable, randomly-bound test container.
        await using var seq = new ContainerBuilder().WithImage("datalust/seq:2025.2")
            .WithEnvironment("ACCEPT_EULA", "Y")
            .WithEnvironment("SEQ_FIRSTRUN_NOAUTHENTICATION", "true")
            .WithPortBinding(80, true).WithPortBinding(5341, true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r.ForPort(80).ForPath("/health")))
            .Build();
        await seq.StartAsync();
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration["Seq:ServerUrl"] = $"http://{seq.Hostname}:{seq.GetMappedPublicPort(5341)}";
        builder.AddHrkObservability("SeqSmoke");
        await using var app = builder.Build();
        app.UseHrkCorrelation();
        var marker = Guid.NewGuid().ToString("N");
        app.MapGet("/test", (ILogger<SeqIntegrationTests> logger) =>
        {
            logger.LogInformation("Seq verification {VerificationId}", marker);
            return "ok";
        });
        await app.StartAsync();
        using var client = app.GetTestClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/test?access_token=do-not-record-this-token");
        request.Headers.Add("X-Correlation-Id", "seq-correlation-test");
        using var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        await app.StopAsync();
        using var seqClient = new HttpClient();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        string events;
        do
        {
            timeout.Token.ThrowIfCancellationRequested();
            events = await seqClient.GetStringAsync($"http://{seq.Hostname}:{seq.GetMappedPublicPort(80)}/api/events?count=100", timeout.Token);
            if (!events.Contains(marker)) await Task.Delay(200, timeout.Token);
        } while (!events.Contains(marker));
        Assert.Contains("SeqSmoke", events);
        Assert.Contains("seq-correlation-test", events);
        Assert.Contains("TraceId", events);
        Assert.Contains("SpanId", events);
        Assert.DoesNotContain("do-not-record-this-token", events);
    }
}
