using System;
using Color_Chan.Discord.Caching.Configurations;
using Color_Chan.Discord.Caching.Extensions;
using Color_Chan.Discord.Caching.Services;
using Color_Chan.Discord.Caching.Services.Implementations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Caching.Tests.Extensions;

[TestFixture]
public class ServiceCollectionExtensionsTests
{
    public void SetUpDistributedCache()
    {
        _serviceProviderDistributed = new ServiceCollection()
            .AddColorChanCache(null, options => { options.Configuration = "connectionString"; })
            .BuildServiceProvider();
    }

    public void SetUpDefaultCache()
    {
        _serviceProviderDefault = new ServiceCollection()
            .AddColorChanCache()
            .BuildServiceProvider();
    }

    private IServiceProvider _serviceProviderDefault = null!;
    private IServiceProvider _serviceProviderDistributed = null!;

    [Test]
    public void Should_resolve_DefaultCacheConfig()
    {
        // Arrange 
        SetUpDefaultCache();

        // Act
        var cacheConfig = _serviceProviderDefault.GetService<IOptions<CacheConfiguration>>();

        // Assert
        cacheConfig.ShouldNotBeNull();
        cacheConfig.Value.ShouldNotBeNull();
        cacheConfig.Value.AbsoluteExpiration.ShouldBe(TimeSpan.FromSeconds(30));
        cacheConfig.Value.SlidingExpiration.ShouldBe(TimeSpan.FromSeconds(15));
    }

    [Test]
    public void Should_resolve_LocalCacheService()
    {
        // Arrange 
        SetUpDefaultCache();

        // Act
        var application = _serviceProviderDefault.GetService<ICacheService>();

        // Assert
        application.ShouldNotBeNull();
        application.GetType().ShouldBe(typeof(LocalCacheService));
    }

    [Test]
    public void Should_resolve_DistributedCacheService()
    {
        // Arrange 
        SetUpDistributedCache();

        // Act
        var application = _serviceProviderDistributed.GetService<ICacheService>();

        // Assert
        application.ShouldNotBeNull();
        application.GetType().ShouldBe(typeof(DistributedCacheService));
    }

    [Test]
    public void Should_resolve_LocalRateLimitStore()
    {
        // Arrange
        SetUpDefaultCache();

        // Act
        var rateLimitStore = _serviceProviderDefault.GetService<IRateLimitStore>();

        // Assert
        rateLimitStore.ShouldBeOfType<LocalRateLimitStore>();
    }

    [Test]
    public void Should_resolve_RedisRateLimitStore()
    {
        // Arrange
        SetUpDistributedCache();

        // Act
        var rateLimitStore = _serviceProviderDistributed.GetService<IRateLimitStore>();

        // Assert
        rateLimitStore.ShouldBeOfType<RedisRateLimitStore>();
    }

    [Test]
    public void Should_resolve_ITypeCacheConfigurationService()
    {
        // Arrange 
        SetUpDistributedCache();

        // Act
        var typeCache = _serviceProviderDefault.GetService<ITypeCacheConfigurationService>();

        // Assert
        typeCache.ShouldNotBeNull();
    }
}