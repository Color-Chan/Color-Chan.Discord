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
public class GuildRateLimitAttributeTests
{
    [Test]
    public async Task Should_ignore_dm()
    {
        // Arrange
        var rateLimitAttribute = new GuildRateLimitAttribute(20, 60);
        var context = new SlashCommandContext
        {
            GuildId = null,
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
            .ReturnsAsync(Result<RateLimitInfo>.FromSuccess(new RateLimitInfo()));

        var serviceProvider = new ServiceCollection()
            .AddSingleton(cacheMock.Object)
            .BuildServiceProvider();

        // Act
        var result = await rateLimitAttribute.CheckRequirementAsync(context, serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
    }

    [TestCaseSource(nameof(GetRateLimitServers))]
    public async Task Should_detect_rate_limit(Tuple<RateLimitInfo, bool> tuple)
    {
        // Arrange
        var (rateLimitServer, shouldBeRateLimited) = tuple;
        var rateLimitAttribute = new GuildRateLimitAttribute(rateLimitServer.Remaining, 60);
        var context = new SlashCommandContext
        {
            User = new DiscordUser(
                new DiscordUserData
                {
                    Id = ulong.MaxValue
                }
            ),
            GuildId = ulong.MaxValue,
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
            .ReturnsAsync(Result<RateLimitInfo>.FromSuccess(rateLimitServer));

        var serviceProvider = new ServiceCollection()
            .AddSingleton(cacheMock.Object)
            .BuildServiceProvider();

        // Act
        var result = await rateLimitAttribute.CheckRequirementAsync(context, serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBe(!shouldBeRateLimited);
    }

    protected static IEnumerable<Tuple<RateLimitInfo, bool>> GetRateLimitServers()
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
        var rateLimitAttribute = new GuildRateLimitAttribute(2, 60);
        var context = new SlashCommandContext
        {
            GuildId = ulong.MaxValue,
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

    [Test]
    public async Task Should_refund_rate_limit_on_failure()
    {
        // Arrange
        var expiration = DateTimeOffset.UtcNow.AddSeconds(20);
        var rateLimitAttribute = new GuildRateLimitAttribute(2, 60) { RefundOnFailure = true };
        var cacheMock = CreateCacheMock(new RateLimitInfo { Remaining = 0, Expiration = expiration });

        // Act
        await rateLimitAttribute.OnInteractionFailedAsync(CreateContext(ulong.MaxValue), CreateServiceProvider(cacheMock));

        // Assert
        cacheMock.Verify(
            service => service.CacheValueAsync(
                It.IsAny<string>(),
                It.Is<RateLimitInfo>(info => info.Remaining == 1),
                null,
                expiration
            ),
            Times.Once
        );
    }

    [Test]
    public async Task Should_not_refund_rate_limit_in_dm()
    {
        // Arrange
        var rateLimitAttribute = new GuildRateLimitAttribute(2, 60) { RefundOnFailure = true };
        var cacheMock = CreateCacheMock(new RateLimitInfo { Remaining = 0, Expiration = DateTimeOffset.UtcNow.AddSeconds(20) });

        // Act
        await rateLimitAttribute.OnInteractionFailedAsync(CreateContext(null), CreateServiceProvider(cacheMock));

        // Assert
        cacheMock.Verify(service => service.CacheValueAsync(It.IsAny<string>(), It.IsAny<RateLimitInfo>(), It.IsAny<TimeSpan?>(), It.IsAny<DateTimeOffset?>()), Times.Never);
    }

    private static SlashCommandContext CreateContext(ulong? guildId)
    {
        return new SlashCommandContext
        {
            GuildId = guildId,
            Data = new DiscordInteractionRequest(
                new DiscordInteractionRequestData
                {
                    Id = 456
                }
            ),
            MethodName = nameof(Should_refund_rate_limit_on_failure)
        };
    }

    private static Mock<ICacheService> CreateCacheMock(RateLimitInfo cachedValue)
    {
        var cacheMock = new Mock<ICacheService>();
        cacheMock.Setup(service => service.GetValueAsync<RateLimitInfo>(It.IsAny<string>()))
            .ReturnsAsync(Result<RateLimitInfo>.FromSuccess(cachedValue));
        return cacheMock;
    }

    private static IServiceProvider CreateServiceProvider(Mock<ICacheService> cacheMock)
    {
        return new ServiceCollection()
            .AddSingleton(cacheMock.Object)
            .BuildServiceProvider();
    }
}