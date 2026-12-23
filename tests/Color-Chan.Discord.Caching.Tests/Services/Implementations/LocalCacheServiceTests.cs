using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Configurations;
using Color_Chan.Discord.Caching.Services.Implementations;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Caching.Tests.Services.Implementations;

[TestFixture]
public class LocalCacheServiceTests : CacheServiceTestBase<LocalCacheService>
{
    [SetUp]
    public void SetUp()
    {
        var typeCache = new TypeCacheConfigurationService(
            new OptionsWrapper<CacheConfiguration>(
                new CacheConfiguration
                {
                    AbsoluteExpiration = TimeSpan.FromSeconds(30),
                    SlidingExpiration = TimeSpan.FromSeconds(15)
                }
            )
        );

        var serviceProvider = new ServiceCollection()
            .AddMemoryCache()
            .BuildServiceProvider();

        var memCache = serviceProvider.GetRequiredService<IMemoryCache>();
        CacheService = new LocalCacheService(memCache, typeCache);
    }

    [Test]
    public async Task GetOrCreateValueAsync_should_work_again_after_getting_the_value_failed()
    {
        // Arrange
        await Should.ThrowAsync<InvalidOperationException>(() => CacheService.GetOrCreateValueAsync<string>("key", () => throw new InvalidOperationException()));

        // Act
        var result = await CacheService.GetOrCreateValueAsync("key", () => Task.FromResult("value")).WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        result.Entity.ShouldBe("value");
    }

    [Test]
    public async Task GetOrCreateValueAsync_should_only_get_the_value_once_for_concurrent_calls()
    {
        // Arrange
        var calls = 0;

        // Act
        await Task.WhenAll(Enumerable.Range(0, 50).Select(_ => CacheService.GetOrCreateValueAsync("key", GetValueAsync)));

        // Assert
        calls.ShouldBe(1);

        async Task<string> GetValueAsync()
        {
            Interlocked.Increment(ref calls);
            await Task.Delay(50);
            return "value";
        }
    }
}