using System;
using System.Net.Http;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Rest.Extensions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Rest.Tests.Extensions;

[TestFixture]
public class ServiceCollectionExtensionsTests
{
    [SetUp]
    public void SetUp()
    {
        _serviceProvider = new ServiceCollection()
                           .AddColorChanDiscordRest("TOKEN")
                           .BuildServiceProvider();
    }

    private IServiceProvider _serviceProvider = null!;

    [Test]
    public void Should_resolve_new_client()
    {
        // Arrange
        var httpClientFactory = _serviceProvider.GetService<IHttpClientFactory>();

        // Act
        var discordClient1 = httpClientFactory!.CreateClient("Discord");
        var discordClient2 = httpClientFactory.CreateClient("Discord");

        // Assert.
        discordClient1.ShouldNotBeNull();
        discordClient2.ShouldNotBeNull();
        discordClient1.BaseAddress.ShouldBe(Constants.DiscordApiUrl);
        discordClient2.BaseAddress.ShouldBe(Constants.DiscordApiUrl);
        discordClient1.GetHashCode().ShouldNotBe(discordClient2.GetHashCode());
    }

    [Test]
    public void Should_resolve_IDiscordHttpClient()
    {
        // Arrange
        var application = _serviceProvider.GetService<IDiscordHttpClient>();
        application.ShouldNotBeNull();
    }

    [Test]
    public void Should_resolve_IDiscordRestApplication()
    {
        // Arrange
        var application = _serviceProvider.GetService<IDiscordRestApplication>();
        application.ShouldNotBeNull();
    }

    [Test]
    public void Should_resolve_IDiscordRestGuild()
    {
        // Arrange
        var application = _serviceProvider.GetService<IDiscordRestGuild>();
        application.ShouldNotBeNull();
    }

    [Test]
    public void Should_resolve_IDiscordRestChannel()
    {
        // Arrange
        var application = _serviceProvider.GetService<IDiscordRestChannel>();
        application.ShouldNotBeNull();
    }
}