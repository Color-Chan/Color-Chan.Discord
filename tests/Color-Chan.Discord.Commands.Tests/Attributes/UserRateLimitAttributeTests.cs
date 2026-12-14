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
public class UserRateLimitAttributeTests
{
    [Test]
    public async Task Should_pass_when_a_use_is_left()
    {
        // Arrange
        var rateLimitAttribute = new UserRateLimitAttribute(2, 60);
        var storeMock = CreateStoreMock(new RateLimitResult(true, 1, DateTimeOffset.UtcNow.AddSeconds(60)));

        // Act
        var result = await rateLimitAttribute.CheckRequirementAsync(CreateContext(), CreateServiceProvider(storeMock));

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        storeMock.Verify(store => store.TryUseAsync("ratelimit:2:60:456:Command:123", "789", 2, TimeSpan.FromSeconds(60), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Should_detect_rate_limit()
    {
        // Arrange
        var expiration = DateTimeOffset.UtcNow.AddSeconds(20);
        var rateLimitAttribute = new UserRateLimitAttribute(2, 60);
        var storeMock = CreateStoreMock(new RateLimitResult(false, 0, expiration));

        // Act
        var result = await rateLimitAttribute.CheckRequirementAsync(CreateContext(), CreateServiceProvider(storeMock));

        // Assert
        var error = result.ErrorResult.ShouldBeOfType<UserRateLimitErrorResult>();
        error.Max.ShouldBe(2);
        error.AbsoluteExpiration.ShouldBe(expiration);
    }

    [Test]
    public async Task Should_use_different_keys_for_different_limits()
    {
        // Arrange
        var storeMock = CreateStoreMock(new RateLimitResult(true, 0, DateTimeOffset.UtcNow.AddSeconds(60)));
        var serviceProvider = CreateServiceProvider(storeMock);

        // Act
        await new UserRateLimitAttribute(1, 12).CheckRequirementAsync(CreateContext(), serviceProvider);
        await new UserRateLimitAttribute(11, 2).CheckRequirementAsync(CreateContext(), serviceProvider);

        // Assert
        storeMock.Verify(store => store.TryUseAsync("ratelimit:1:12:456:Command:123", It.IsAny<string>(), 1, It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()), Times.Once);
        storeMock.Verify(store => store.TryUseAsync("ratelimit:11:2:456:Command:123", It.IsAny<string>(), 11, It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Should_refund_rate_limit_on_failure()
    {
        // Arrange
        var rateLimitAttribute = new UserRateLimitAttribute(2, 60) { RefundOnFailure = true };
        var storeMock = CreateStoreMock(new RateLimitResult(true, 1, DateTimeOffset.UtcNow.AddSeconds(60)));

        // Act
        await rateLimitAttribute.OnInteractionFailedAsync(CreateContext(), CreateServiceProvider(storeMock));

        // Assert
        storeMock.Verify(store => store.RefundAsync("ratelimit:2:60:456:Command:123", "789", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Should_not_refund_rate_limit_when_refund_is_disabled()
    {
        // Arrange
        var rateLimitAttribute = new UserRateLimitAttribute(2, 60);
        var storeMock = CreateStoreMock(new RateLimitResult(true, 1, DateTimeOffset.UtcNow.AddSeconds(60)));

        // Act
        await rateLimitAttribute.OnInteractionFailedAsync(CreateContext(), CreateServiceProvider(storeMock));

        // Assert
        storeMock.Verify(store => store.RefundAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static SlashCommandContext CreateContext()
    {
        return new SlashCommandContext
        {
            User = new DiscordUser(
                new DiscordUserData
                {
                    Id = 123
                }
            ),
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