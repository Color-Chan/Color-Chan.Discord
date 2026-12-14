using System;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Models;
using Color_Chan.Discord.Caching.Services;
using Color_Chan.Discord.Commands.Attributes.ProvidedRequirements;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Results;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Rest.Models;
using Color_Chan.Discord.Rest.Models.Interaction;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Attributes;

[TestFixture]
public class GuildRateLimitAttributeTests
{
    [Test]
    public async Task Should_ignore_dm()
    {
        // Arrange
        var rateLimitAttribute = new GuildRateLimitAttribute(20, 60);
        var storeMock = CreateStoreMock(new RateLimitResult(false, 0, DateTimeOffset.UtcNow.AddSeconds(60)));

        // Act
        var result = await rateLimitAttribute.CheckRequirementAsync(CreateContext(null), CreateServiceProvider(storeMock));

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        storeMock.Verify(store => store.TryUseAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Should_pass_when_a_use_is_left()
    {
        // Arrange
        var rateLimitAttribute = new GuildRateLimitAttribute(2, 60);
        var storeMock = CreateStoreMock(new RateLimitResult(true, 1, DateTimeOffset.UtcNow.AddSeconds(60)));

        // Act
        var result = await rateLimitAttribute.CheckRequirementAsync(CreateContext(321), CreateServiceProvider(storeMock));

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        storeMock.Verify(store => store.TryUseAsync("ratelimit:2:60:456:Command:321", "789", 2, TimeSpan.FromSeconds(60), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Should_detect_rate_limit()
    {
        // Arrange
        var rateLimitAttribute = new GuildRateLimitAttribute(2, 60);
        var storeMock = CreateStoreMock(new RateLimitResult(false, 0, DateTimeOffset.UtcNow.AddSeconds(20)));

        // Act
        var result = await rateLimitAttribute.CheckRequirementAsync(CreateContext(321), CreateServiceProvider(storeMock));

        // Assert
        var error = result.ErrorResult.ShouldBeOfType<GuildRateLimitErrorResult>();
        error.Max.ShouldBe(2);
    }

    [Test]
    public async Task Should_refund_rate_limit_on_failure()
    {
        // Arrange
        var rateLimitAttribute = new GuildRateLimitAttribute(2, 60) { RefundOnFailure = true };
        var storeMock = CreateStoreMock(new RateLimitResult(true, 1, DateTimeOffset.UtcNow.AddSeconds(60)));

        // Act
        await rateLimitAttribute.OnInteractionFailedAsync(CreateContext(321), CreateServiceProvider(storeMock));

        // Assert
        storeMock.Verify(store => store.RefundAsync("ratelimit:2:60:456:Command:321", "789", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Should_not_refund_rate_limit_in_dm()
    {
        // Arrange
        var rateLimitAttribute = new GuildRateLimitAttribute(2, 60) { RefundOnFailure = true };
        var storeMock = CreateStoreMock(new RateLimitResult(true, 1, DateTimeOffset.UtcNow.AddSeconds(60)));

        // Act
        await rateLimitAttribute.OnInteractionFailedAsync(CreateContext(null), CreateServiceProvider(storeMock));

        // Assert
        storeMock.Verify(store => store.RefundAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static SlashCommandContext CreateContext(ulong? guildId)
    {
        return new SlashCommandContext
        {
            User = new DiscordUser(
                new DiscordUserData
                {
                    Id = 123
                }
            ),
            GuildId = guildId,
            Data = new DiscordInteractionRequest(
                new DiscordInteractionRequestData
                {
                    Id = 456
                }
            ),
            InteractionId = 789,
            MethodName = "Command"
        };
    }

    private static Mock<IRateLimitStore> CreateStoreMock(RateLimitResult rateLimitResult)
    {
        var storeMock = new Mock<IRateLimitStore>();
        storeMock.Setup(store => store.TryUseAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(rateLimitResult);
        storeMock.Setup(store => store.RefundAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        return storeMock;
    }

    private static IServiceProvider CreateServiceProvider(Mock<IRateLimitStore> storeMock)
    {
        return new ServiceCollection()
            .AddSingleton(storeMock.Object)
            .BuildServiceProvider();
    }
}