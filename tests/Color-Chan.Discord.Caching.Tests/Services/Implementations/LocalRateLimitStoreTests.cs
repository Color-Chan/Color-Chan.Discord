using System;
using System.Linq;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Services.Implementations;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Caching.Tests.Services.Implementations;

[TestFixture]
public class LocalRateLimitStoreTests
{
    [SetUp]
    public void SetUp()
    {
        _now = DateTimeOffset.UtcNow;
        var timeProviderMock = new Mock<TimeProvider>();
        timeProviderMock.Setup(provider => provider.GetUtcNow()).Returns(() => _now);
        _store = new LocalRateLimitStore(new MemoryCache(new MemoryCacheOptions()), timeProviderMock.Object);
    }

    private static readonly TimeSpan Window = TimeSpan.FromSeconds(10);
    private DateTimeOffset _now;
    private LocalRateLimitStore _store = null!;

    [Test]
    public async Task Should_allow_uses_until_max()
    {
        // Act
        var first = await _store.TryUseAsync("key", "1", 2, Window);
        var second = await _store.TryUseAsync("key", "2", 2, Window);
        var third = await _store.TryUseAsync("key", "3", 2, Window);

        // Assert
        first.IsAllowed.ShouldBeTrue();
        first.Remaining.ShouldBe(1);
        second.IsAllowed.ShouldBeTrue();
        second.Remaining.ShouldBe(0);
        third.IsAllowed.ShouldBeFalse();
        third.Expiration.ShouldBe(_now.Add(Window));
    }

    [Test]
    public async Task Should_start_a_new_window_after_expiration()
    {
        // Arrange
        await _store.TryUseAsync("key", "1", 1, Window);

        // Act
        _now = _now.Add(Window);
        var use = await _store.TryUseAsync("key", "2", 1, Window);

        // Assert
        use.IsAllowed.ShouldBeTrue();
        use.Expiration.ShouldBe(_now.Add(Window));
    }

    [Test]
    public async Task Should_give_back_a_use_once()
    {
        // Arrange
        await _store.TryUseAsync("key", "1", 1, Window);

        // Act
        var firstRefund = await _store.RefundAsync("key", "1");
        var secondRefund = await _store.RefundAsync("key", "1");
        var use = await _store.TryUseAsync("key", "2", 1, Window);
        var extraUse = await _store.TryUseAsync("key", "3", 1, Window);

        // Assert
        firstRefund.ShouldBeTrue();
        secondRefund.ShouldBeFalse();
        use.IsAllowed.ShouldBeTrue();
        extraUse.IsAllowed.ShouldBeFalse();
    }

    [Test]
    public async Task Should_not_give_back_a_use_to_a_newer_window()
    {
        // Arrange
        await _store.TryUseAsync("key", "1", 1, Window);
        _now = _now.Add(Window);
        await _store.TryUseAsync("key", "2", 1, Window);

        // Act
        var refunded = await _store.RefundAsync("key", "1");
        var use = await _store.TryUseAsync("key", "3", 1, Window);

        // Assert
        refunded.ShouldBeFalse();
        use.IsAllowed.ShouldBeFalse();
    }

    [Test]
    public async Task Should_not_allow_more_than_max_in_parallel()
    {
        // Act
        var uses = await Task.WhenAll(Enumerable.Range(0, 100).Select(i => Task.Run(() => _store.TryUseAsync("key", i.ToString(), 10, Window))));

        // Assert
        uses.Count(use => use.IsAllowed).ShouldBe(10);
    }
}