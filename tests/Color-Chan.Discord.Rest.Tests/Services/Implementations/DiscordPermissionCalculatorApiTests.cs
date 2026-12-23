using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Color_Chan.Discord.Core;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Rest.Extensions;
using Color_Chan.Discord.Rest.Services;
using Color_Chan.Discord.Rest.Services.Implementations;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Rest.Tests.Services.Implementations;

/// <summary>
///     Runs the calculator with the real REST client, JSON models and cache. Only the HTTP responses are fake.
/// </summary>
[TestFixture]
public class DiscordPermissionCalculatorApiTests
{
    private const ulong ApplicationId = 111111111111111111;
    private const ulong GuildId = 333333333333333333;
    private const ulong ChannelId = 444444444444444444;
    private const string UserPath = "users/@me";
    private const string GuildPath = "guilds/333333333333333333";
    private const string MemberPath = "guilds/333333333333333333/members/222222222222222222";
    private const string ChannelPath = "channels/444444444444444444";

    private FakeDiscordApiHandler _api = null!;
    private IDiscordPermissionCalculator _calculator = null!;
    private ServiceProvider _serviceProvider = null!;

    [SetUp]
    public void SetUp()
    {
        _api = new FakeDiscordApiHandler();
        _api.SetResponse(UserPath, """{ "id": "222222222222222222", "username": "bot", "discriminator": "0000", "avatar": null, "bot": true }""");
        _api.SetResponse(MemberPath, """{ "roles": ["555555555555555555", "666666666666666666"], "joined_at": "2021-01-01T00:00:00+00:00", "deaf": false, "mute": false }""");
        SetupGuild("0");
        SetupChannel("");

        var services = new ServiceCollection();
        services.AddColorChanDiscordRest("TOKEN", restOptions: options => options.UseRateLimiting = false);
        services.AddHttpClient("Discord").ConfigurePrimaryHttpMessageHandler(() => _api);
        services.AddSingleton(new DiscordTokens("TOKEN", "PUBLIC_TOKEN", ApplicationId));
        services.AddTransient<IDiscordPermissionCalculator, DiscordPermissionCalculator>();

        _serviceProvider = services.BuildServiceProvider();
        _calculator = _serviceProvider.GetRequiredService<IDiscordPermissionCalculator>();
    }

    [TearDown]
    public void TearDown()
    {
        _serviceProvider.Dispose();
        _api.Dispose();
    }

    [Test]
    public async Task Should_apply_all_the_levels_of_a_real_response()
    {
        // Arrange
        // The member overwrite comes first and @everyone last, so the list order would give another result.
        SetupChannel(
            """
            { "id": "222222222222222222", "type": 1, "allow": "2048", "deny": "64" },
            { "id": "555555555555555555", "type": 0, "allow": "274877906944", "deny": "2048" },
            { "id": "666666666666666666", "type": 0, "allow": "64", "deny": "274877906944" },
            { "id": "777777777777777777", "type": 0, "allow": "8", "deny": "1024" },
            { "id": "333333333333333333", "type": 0, "allow": "0", "deny": "2048" }
            """
        );

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldBe(
            DiscordPermission.ViewChannel | DiscordPermission.SendMessages | DiscordPermission.Connect | DiscordPermission.SendMessagesInThreads
        );
    }

    [Test]
    public async Task Should_give_an_administrator_every_permission()
    {
        // Arrange
        SetupGuild("8");

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldBe(Enum.GetValues<DiscordPermission>().Aggregate((current, permission) => current | permission));
    }

    [TestCase("Missing Access", 50001, HttpStatusCode.Forbidden)]
    [TestCase("Unknown Channel", 10003, HttpStatusCode.NotFound)]
    public async Task Should_handle_a_channel_the_bot_can_not_access(string message, int code, HttpStatusCode statusCode)
    {
        // Arrange
        _api.SetResponse(ChannelPath, $$"""{ "message": "{{message}}", "code": {{code}} }""", statusCode);

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldBe(DiscordPermission.Connect);
    }

    [Test]
    public async Task Should_request_the_bot_user_once()
    {
        // Act
        var first = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);
        var second = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        first.IsSuccessful.ShouldBeTrue();
        second.Entity.ShouldBe(first.Entity);
        _api.RequestedPaths.ShouldBe([GuildPath, UserPath, MemberPath, ChannelPath, GuildPath, MemberPath, ChannelPath]);
    }

    /// <summary>
    ///     Sets a guild where @everyone can view the channel and send messages, and the first role of the bot can connect.
    /// </summary>
    private void SetupGuild(string otherRolePermissions)
    {
        _api.SetResponse(
            GuildPath,
            $$"""
              {
                "id": "333333333333333333",
                "name": "Guild",
                "owner_id": "888888888888888888",
                "roles": [
                  { "id": "333333333333333333", "name": "@everyone", "permissions": "3072" },
                  { "id": "555555555555555555", "name": "First", "permissions": "1048576" },
                  { "id": "666666666666666666", "name": "Second", "permissions": "{{otherRolePermissions}}" },
                  { "id": "777777777777777777", "name": "Not assigned", "permissions": "8" }
                ]
              }
              """
        );
    }

    private void SetupChannel(string overwrites)
    {
        _api.SetResponse(ChannelPath, $$"""{ "id": "444444444444444444", "type": 0, "guild_id": "333333333333333333", "permission_overwrites": [{{overwrites}}] }""");
    }
}
