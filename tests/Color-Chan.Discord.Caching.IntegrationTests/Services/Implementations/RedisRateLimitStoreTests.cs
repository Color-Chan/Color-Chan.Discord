using System;
using System.Linq;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Services.Implementations;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Shouldly;
using Testcontainers.Redis;

namespace Color_Chan.Discord.Caching.IntegrationTests.Services.Implementations;

[TestFixture]
public class RedisRateLimitStoreTests
{
    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _redisContainer = new RedisBuilder("redis:7-alpine").Build();
        await _redisContainer.StartAsync();
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        await _redisContainer.DisposeAsync();
    }

    [SetUp]
    public void SetUp()
    {
        var options = Options.Create(
            new RedisCacheOptions
            {
                Configuration = _redisContainer.GetConnectionString(),
                InstanceName = $"{Guid.NewGuid():N}:"
            }
        );
        _firstInstance = new RedisRateLimitStore(options);
        _secondInstance = new RedisRateLimitStore(options);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _firstInstance.DisposeAsync();
        await _secondInstance.DisposeAsync();
    }

    private static readonly TimeSpan Window = TimeSpan.FromSeconds(30);
    private RedisContainer _redisContainer = null!;
    private RedisRateLimitStore _firstInstance = null!;
    private RedisRateLimitStore _secondInstance = null!;

    [Test]
    public async Task Should_allow_uses_until_max_across_instances()
    {
        // Act
        var first = await _firstInstance.TryUseAsync("key", "1", 2, Window);
        var second = await _secondInstance.TryUseAsync("key", "2", 2, Window);
        var third = await _firstInstance.TryUseAsync("key", "3", 2, Window);

        // Assert
        first.IsAllowed.ShouldBeTrue();
        first.Remaining.ShouldBe(1);
        second.IsAllowed.ShouldBeTrue();
        second.Remaining.ShouldBe(0);
        third.IsAllowed.ShouldBeFalse();
        third.Expiration.ShouldBeInRange(DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.Add(Window));
    }

    [Test]
    public async Task Should_give_back_a_use_once()
    {
        // Arrange
        await _firstInstance.TryUseAsync("key", "1", 1, Window);

        // Act
        var firstRefund = await _secondInstance.RefundAsync("key", "1");
        var secondRefund = await _firstInstance.RefundAsync("key", "1");
        var use = await _firstInstance.TryUseAsync("key", "2", 1, Window);
        var extraUse = await _secondInstance.TryUseAsync("key", "3", 1, Window);

        // Assert
        firstRefund.ShouldBeTrue();
        secondRefund.ShouldBeFalse();
        use.IsAllowed.ShouldBeTrue();
        extraUse.IsAllowed.ShouldBeFalse();
    }

    [Test]
    public async Task Should_not_give_back_a_denied_use()
    {
        // Arrange
        await _firstInstance.TryUseAsync("key", "1", 1, Window);
        await _firstInstance.TryUseAsync("key", "2", 1, Window);

        // Act
        var refunded = await _firstInstance.RefundAsync("key", "2");

        // Assert
        refunded.ShouldBeFalse();
    }

    [Test]
    public async Task Should_not_give_back_a_use_to_a_newer_window()
    {
        // Arrange
        var shortWindow = TimeSpan.FromMilliseconds(500);
        await _firstInstance.TryUseAsync("key", "1", 1, shortWindow);
        await Task.Delay(shortWindow * 2);
        var newWindowUse = await _secondInstance.TryUseAsync("key", "2", 1, shortWindow);

        // Act
        var refunded = await _firstInstance.RefundAsync("key", "1");
        var extraUse = await _secondInstance.TryUseAsync("key", "3", 1, shortWindow);

        // Assert
        newWindowUse.IsAllowed.ShouldBeTrue();
        refunded.ShouldBeFalse();
        extraUse.IsAllowed.ShouldBeFalse();
    }

    [Test]
    public async Task Should_not_allow_more_than_max_in_parallel_across_instances()
    {
        // Act
        var uses = await Task.WhenAll(
            Enumerable.Range(0, 200)
                .Select(i => (i % 2 == 0 ? _firstInstance : _secondInstance).TryUseAsync("key", i.ToString(), 25, Window))
        );

        // Assert
        uses.Count(use => use.IsAllowed).ShouldBe(25);
    }
}