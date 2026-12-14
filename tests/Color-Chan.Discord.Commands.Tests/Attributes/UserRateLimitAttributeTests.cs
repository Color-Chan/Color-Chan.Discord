using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Services;
using Color_Chan.Discord.Commands.Attributes.ProvidedRequirements;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Results;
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
    [TestCaseSource(nameof(GetRateLimitUsers))]
    public async Task Should_detect_rate_limit(Tuple<RateLimitInfo, bool> tuple)
    {
        // Arrange
        var (rateLimitUser, shouldBeRateLimited) = tuple;
        var rateLimitAttribute = new UserRateLimitAttribute(rateLimitUser.Remaining, 60);
        var context = new SlashCommandContext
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
            MethodName = nameof(Should_detect_rate_limit)
        };
        var cacheMock = new Mock<ICacheService>();
        cacheMock.Setup(service => service.GetValueAsync<RateLimitInfo>(It.IsAny<string>()))
            .ReturnsAsync(Result<RateLimitInfo>.FromSuccess(rateLimitUser));

        var serviceProvider = new ServiceCollection()
            .AddSingleton(cacheMock.Object)
            .BuildServiceProvider();

        // Act
        var result = await rateLimitAttribute.CheckRequirementAsync(context, serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBe(!shouldBeRateLimited);
    }

    protected static IEnumerable<Tuple<RateLimitInfo, bool>> GetRateLimitUsers()
    {
        for (var i = 5 - 1; i >= 0; i--)
        {
            yield return new Tuple<RateLimitInfo, bool>(
                new RateLimitInfo
                {
                    Expiration = DateTimeOffset.UtcNow.AddSeconds(20),
                    Remaining = i
                },
                i == 0
            );
        }
    }

    [Test]
    public async Task Should_detect_new_rate_limit()
    {
        // Arrange
        var rateLimitAttribute = new UserRateLimitAttribute(2, 60);
        var context = new SlashCommandContext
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
            MethodName = nameof(Should_detect_rate_limit)
        };
        var cacheMock = new Mock<ICacheService>();
        cacheMock.Setup(service => service.GetValueAsync<RateLimitInfo>(It.IsAny<string>()))
            .ReturnsAsync(Result<RateLimitInfo>.FromError(default, new ErrorResult("error message")));

        var serviceProvider = new ServiceCollection()
            .AddSingleton(cacheMock.Object)
            .BuildServiceProvider();

        // Act
        var result = await rateLimitAttribute.CheckRequirementAsync(context, serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
    }

    [TestCase(0, 1)]
    [TestCase(2, 2)]
    public async Task Should_refund_rate_limit_on_failure(int remaining, int expectedRemaining)
    {
        // Arrange
        var expiration = DateTimeOffset.UtcNow.AddSeconds(20);
        var rateLimitAttribute = new UserRateLimitAttribute(2, 60) { RefundOnFailure = true };
        var cacheMock = CreateCacheMock(Result<RateLimitInfo>.FromSuccess(new RateLimitInfo { Remaining = remaining, Expiration = expiration }));

        // Act
        await rateLimitAttribute.OnInteractionFailedAsync(CreateContext(), CreateServiceProvider(cacheMock));

        // Assert
        cacheMock.Verify(
            service => service.CacheValueAsync(
                It.IsAny<string>(),
                It.Is<RateLimitInfo>(info => info.Remaining == expectedRemaining && info.Expiration == expiration),
                null,
                expiration
            ),
            Times.Once
        );
    }

    [Test]
    public async Task Should_not_refund_rate_limit_when_refund_is_disabled()
    {
        // Arrange
        var rateLimitAttribute = new UserRateLimitAttribute(2, 60);
        var cacheMock = CreateCacheMock(Result<RateLimitInfo>.FromSuccess(new RateLimitInfo { Remaining = 0, Expiration = DateTimeOffset.UtcNow.AddSeconds(20) }));

        // Act
        await rateLimitAttribute.OnInteractionFailedAsync(CreateContext(), CreateServiceProvider(cacheMock));

        // Assert
        cacheMock.Verify(service => service.CacheValueAsync(It.IsAny<string>(), It.IsAny<RateLimitInfo>(), It.IsAny<TimeSpan?>(), It.IsAny<DateTimeOffset?>()), Times.Never);
    }

    [Test]
    public async Task Should_not_refund_expired_rate_limit()
    {
        // Arrange
        var rateLimitAttribute = new UserRateLimitAttribute(2, 60) { RefundOnFailure = true };
        var cacheMock = CreateCacheMock(Result<RateLimitInfo>.FromError(default, new ErrorResult("not cached")));

        // Act
        await rateLimitAttribute.OnInteractionFailedAsync(CreateContext(), CreateServiceProvider(cacheMock));

        // Assert
        cacheMock.Verify(service => service.CacheValueAsync(It.IsAny<string>(), It.IsAny<RateLimitInfo>(), It.IsAny<TimeSpan?>(), It.IsAny<DateTimeOffset?>()), Times.Never);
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
            MethodName = nameof(Should_refund_rate_limit_on_failure)
        };
    }

    private static Mock<ICacheService> CreateCacheMock(Result<RateLimitInfo> cachedValue)
    {
        var cacheMock = new Mock<ICacheService>();
        cacheMock.Setup(service => service.GetValueAsync<RateLimitInfo>(It.IsAny<string>()))
            .ReturnsAsync(cachedValue);
        return cacheMock;
    }

    private static IServiceProvider CreateServiceProvider(Mock<ICacheService> cacheMock)
    {
        return new ServiceCollection()
            .AddSingleton(cacheMock.Object)
            .BuildServiceProvider();
    }
}