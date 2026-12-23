using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Rest.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Rest.Tests.Logging;

[TestFixture]
public class RequestLoggingTests
{
    private const string Token = "secret-interaction-token";

    [Test]
    public async Task Should_not_log_interaction_tokens()
    {
        // Arrange
        using var logs = new CapturingLoggerProvider();
        await using var serviceProvider = BuildServiceProvider(logs, CreateRateLimitedResponse);
        var restApplication = serviceProvider.GetRequiredService<IDiscordRestApplication>();

        // Act: the second request is prevented by the rate limit of the first one, which logs a warning.
        await restApplication.DeleteOriginalInteractionResponseAsync(1, Token);
        await restApplication.DeleteOriginalInteractionResponseAsync(1, Token);

        // Assert
        logs.Messages.ShouldContain(x => x.StartsWith("Warning: A rate limit has been prevented"));
        logs.Messages.ShouldNotContain(x => x.Contains(Token));
        logs.Messages.ShouldContain(x => x.Contains("DELETE /api/v10/webhooks/1/REDACTED/messages/@original") && x.Contains("204"));
    }

    [Test]
    public async Task Should_not_log_interaction_tokens_of_failed_requests()
    {
        // Arrange
        using var logs = new CapturingLoggerProvider();
        await using var serviceProvider = BuildServiceProvider(logs, () => throw new InvalidOperationException("Connection failed"));
        var restApplication = serviceProvider.GetRequiredService<IDiscordRestApplication>();

        // Act
        try
        {
            await restApplication.DeleteOriginalInteractionResponseAsync(1, Token);
        }
        catch (InvalidOperationException)
        {
            // Only the logs matter for this test.
        }

        // Assert
        logs.Messages.ShouldNotContain(x => x.Contains(Token));
        logs.Messages.ShouldContain(x => x.Contains("/webhooks/1/REDACTED/messages/@original") && x.Contains("Connection failed"));
    }

    private static HttpResponseMessage CreateRateLimitedResponse()
    {
        var response = new HttpResponseMessage(HttpStatusCode.NoContent);
        var resetsAt = DateTimeOffset.UtcNow.AddMilliseconds(500).ToUnixTimeMilliseconds() / 1000d;
        response.Headers.Add("X-RateLimit-Limit", "1");
        response.Headers.Add("X-RateLimit-Remaining", "0");
        response.Headers.Add("X-RateLimit-Reset", resetsAt.ToString(CultureInfo.InvariantCulture));
        response.Headers.Add("X-RateLimit-Reset-After", "0.5");
        response.Headers.Add("X-RateLimit-Bucket", "bucket");
        return response;
    }

    private static ServiceProvider BuildServiceProvider(ILoggerProvider logs, Func<HttpResponseMessage> createResponse)
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(createResponse);

        var services = new ServiceCollection()
            .AddLogging(builder => builder.SetMinimumLevel(LogLevel.Trace).AddProvider(logs))
            .AddColorChanDiscordRest("TOKEN");
        services.AddHttpClient("Discord").ConfigurePrimaryHttpMessageHandler(() => handler.Object);
        return services.BuildServiceProvider();
    }
}