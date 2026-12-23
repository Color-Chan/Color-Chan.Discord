using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Services;
using Color_Chan.Discord.Core;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Guild;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Models;
using Color_Chan.Discord.Rest.Models.Guild;
using Color_Chan.Discord.Rest.Services.Implementations;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Rest.Tests.Services.Implementations;

[TestFixture]
public class DiscordPermissionCalculatorTests
{
    private const ulong ApplicationId = 1;
    private const ulong BotUserId = 2;
    private const ulong OwnerId = 3;
    private const ulong GuildId = 10;
    private const ulong ChannelId = 20;
    private const ulong RoleId = 30;
    private const ulong OtherRoleId = 31;
    private const ulong UnassignedRoleId = 32;
    private const string CacheKey = "bot-user-id:1";

    private static readonly DiscordPermission AllPermissions = Enum.GetValues<DiscordPermission>().Aggregate((current, permission) => current | permission);

    private Mock<ICacheService> _cacheService = null!;
    private DiscordPermissionCalculator _calculator = null!;
    private Mock<IDiscordRestChannel> _restChannel = null!;
    private Mock<IDiscordRestGuild> _restGuild = null!;
    private Mock<IDiscordRestUser> _restUser = null!;

    [SetUp]
    public void SetUp()
    {
        _restGuild = new Mock<IDiscordRestGuild>();
        _restGuild.Setup(x => x.GetGuildMemberAsync(GuildId, It.IsAny<ulong>(), default))
            .ReturnsAsync(Result<IDiscordGuildMember>.FromError(null, new ErrorResult("Unknown Member")));
        SetupMember(RoleId, OtherRoleId);

        _restUser = new Mock<IDiscordRestUser>();
        _restUser.Setup(x => x.GetCurrentUser(default))
            .ReturnsAsync(Result<IDiscordUser>.FromSuccess(new DiscordUser(new DiscordUserData { Id = BotUserId })));

        _cacheService = new Mock<ICacheService>();
        _cacheService.Setup(x => x.GetValueAsync<ulong>(CacheKey))
            .ReturnsAsync(Result<ulong>.FromError(default, new ErrorResult("Not cached")));

        _restChannel = new Mock<IDiscordRestChannel>();
        SetupChannel();

        _calculator = new DiscordPermissionCalculator(
            _restGuild.Object,
            _restChannel.Object,
            _restUser.Object,
            _cacheService.Object,
            new DiscordTokens("", "", ApplicationId)
        );
    }

    [TestCase(DiscordPermission.Connect, DiscordPermission.Speak, DiscordPermission.Connect | DiscordPermission.Speak)]
    [TestCase(DiscordPermission.Connect, DiscordPermission.None, DiscordPermission.Connect)]
    [TestCase(DiscordPermission.Speak | DiscordPermission.AddReactions, DiscordPermission.Stream, DiscordPermission.Stream | DiscordPermission.Speak | DiscordPermission.AddReactions)]
    [TestCase(DiscordPermission.Connect | DiscordPermission.ChangeNickname, DiscordPermission.Speak, DiscordPermission.Connect | DiscordPermission.Speak | DiscordPermission.ChangeNickname)]
    public async Task Should_calculate_permissions(DiscordPermission expected, DiscordPermission deny, DiscordPermission botPerms)
    {
        // Arrange
        SetupGuild(Role(RoleId, botPerms));
        SetupChannel(Overwrite(RoleId, deny: deny));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, expected);
    }

    [TestCase("@everyone")]
    [TestCase("other name")]
    public async Task Should_include_the_base_permissions_of_everyone(string everyoneName)
    {
        // Arrange
        SetupGuild(
            Role(GuildId, DiscordPermission.ViewChannel, everyoneName),
            Role(RoleId, DiscordPermission.Connect),
            Role(UnassignedRoleId, DiscordPermission.BanMembers, "@everyone")
        );

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.ViewChannel | DiscordPermission.Connect);
    }

    [TestCase(GuildId)]
    [TestCase(RoleId)]
    public async Task Should_give_administrators_all_permissions(ulong administratorRoleId)
    {
        // Arrange
        SetupGuild(Role(administratorRoleId, DiscordPermission.Administrator));
        SetupChannel(Overwrite(BotUserId, deny: DiscordPermission.SendMessages));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, AllPermissions);
    }

    [Test]
    public async Task Should_give_the_guild_owner_all_permissions()
    {
        // Arrange
        SetupGuild(BotUserId, Role(GuildId, DiscordPermission.ViewChannel));
        SetupChannel(Overwrite(BotUserId, deny: DiscordPermission.ViewChannel));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, AllPermissions);
    }

    [Test]
    public async Task Should_let_a_role_allow_win_from_the_deny_of_another_role([Values] bool reversed)
    {
        // Arrange
        SetupGuild();
        SetupChannel(
            reversed,
            Overwrite(RoleId, DiscordPermission.SendMessages),
            Overwrite(OtherRoleId, deny: DiscordPermission.SendMessages)
        );

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.SendMessages);
    }

    [Test]
    public async Task Should_apply_role_overwrites_after_everyone([Values] bool reversed)
    {
        // Arrange
        SetupGuild(Role(GuildId, DiscordPermission.SendMessages));
        SetupChannel(
            reversed,
            Overwrite(GuildId, DiscordPermission.Connect, DiscordPermission.SendMessages),
            Overwrite(RoleId, DiscordPermission.SendMessages, DiscordPermission.Connect)
        );

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.SendMessages);
    }

    [Test]
    public async Task Should_apply_the_member_overwrite_last([Values] bool reversed)
    {
        // Arrange
        SetupGuild();
        SetupChannel(
            reversed,
            Overwrite(GuildId, deny: DiscordPermission.SendMessages),
            Overwrite(RoleId, DiscordPermission.Connect, DiscordPermission.SendMessages),
            Overwrite(BotUserId, DiscordPermission.SendMessages, DiscordPermission.Connect)
        );

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.SendMessages);
    }

    [Test]
    public async Task Should_ignore_overwrites_for_other_targets()
    {
        // Arrange
        SetupGuild(Role(GuildId, DiscordPermission.SendMessages));
        SetupChannel(
            Overwrite(ApplicationId, deny: DiscordPermission.SendMessages),
            Overwrite(UnassignedRoleId, deny: DiscordPermission.SendMessages)
        );

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.SendMessages);
    }

    [Test]
    public async Task Should_cache_the_bot_user_id_without_expiration()
    {
        // Arrange
        SetupGuild();

        // Act
        await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        _cacheService.Verify(x => x.CacheValueAsync(CacheKey, BotUserId, null, (TimeSpan?)null), Times.Once);
    }

    [Test]
    public async Task Should_use_the_cached_bot_user_id()
    {
        // Arrange
        SetupGuild(Role(RoleId, DiscordPermission.Connect));
        _cacheService.Setup(x => x.GetValueAsync<ulong>(CacheKey)).ReturnsAsync(Result<ulong>.FromSuccess(BotUserId));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.Connect);
        _restUser.Verify(x => x.GetCurrentUser(default), Times.Never);
    }

    [Test]
    public async Task Should_return_the_error_and_not_cache_when_the_bot_user_is_unavailable()
    {
        // Arrange
        SetupGuild();
        var error = new ErrorResult("Unauthorized");
        _restUser.Setup(x => x.GetCurrentUser(default)).ReturnsAsync(Result<IDiscordUser>.FromError(null, error));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        result.ErrorResult.ShouldBe(error);
        _cacheService.Verify(x => x.CacheValueAsync(It.IsAny<string>(), It.IsAny<ulong>(), It.IsAny<TimeSpan?>(), It.IsAny<TimeSpan?>()), Times.Never);
    }

    [TestCase("Missing Access")]
    [TestCase("Unknown Channel")]
    public async Task Should_remove_view_and_send_for_an_inaccessible_channel(string errorMessage)
    {
        // Arrange
        SetupGuild(Role(GuildId, DiscordPermission.ViewChannel | DiscordPermission.SendMessages | DiscordPermission.Connect));
        SetupChannelError(new ErrorResult(errorMessage));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.Connect);
    }

    [Test]
    public async Task Should_return_other_channel_errors()
    {
        // Arrange
        SetupGuild();
        var error = new ErrorResult("Internal Server Error");
        SetupChannelError(error);

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        result.ErrorResult.ShouldBe(error);
    }

    /// <summary>
    ///     The calculation treats every permission bit on its own, so all the combinations of a single permission cover the
    ///     whole calculation for bots that aren't an administrator or owner.
    /// </summary>
    [Test]
    public async Task Should_be_correct_for_every_combination_of_roles_and_overwrites([Values] bool reversed)
    {
        const DiscordPermission permission = DiscordPermission.SendMessages;
        DiscordPermission[] options = [DiscordPermission.None, permission];
        var overwriteOptions = (from allow in options from deny in options select (Allow: allow, Deny: deny)).ToList();
        var combinations =
            from everyoneRole in options
            from role in options
            from otherRole in options
            from everyone in overwriteOptions
            from first in overwriteOptions
            from second in overwriteOptions
            from member in overwriteOptions
            select (everyoneRole, role, otherRole, everyone, first, second, member);

        var count = 0;
        foreach (var (everyoneRole, role, otherRole, everyone, first, second, member) in combinations)
        {
            // Arrange
            SetupGuild(Role(GuildId, everyoneRole), Role(RoleId, role), Role(OtherRoleId, otherRole));
            SetupChannel(
                reversed,
                Overwrite(GuildId, everyone.Allow, everyone.Deny),
                Overwrite(RoleId, first.Allow, first.Deny),
                Overwrite(BotUserId, member.Allow, member.Deny),
                Overwrite(OtherRoleId, second.Allow, second.Deny)
            );

            // The most specific level that says something about the permission decides, and there an allow wins.
            var expected = Decide(member.Allow, member.Deny) ??
                           Decide(first.Allow | second.Allow, first.Deny | second.Deny) ?? Decide(everyone.Allow, everyone.Deny) ?? (everyoneRole | role | otherRole) == permission;

            // Act
            var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

            // Assert
            result.IsSuccessful.ShouldBeTrue();
            result.Entity.ShouldBe(
                expected ? permission : DiscordPermission.None,
                $"base: {everyoneRole}, {role}, {otherRole}; everyone: {everyone}; roles: {first}, {second}; member: {member}"
            );
            count++;
        }

        count.ShouldBe(2048);

        static bool? Decide(DiscordPermission allow, DiscordPermission deny)
        {
            return allow == permission ? true : deny == permission ? false : null;
        }
    }

    /// <summary>
    ///     Uses all 64 bits, because Discord can send permissions that <see cref="DiscordPermission" /> doesn't have yet.
    /// </summary>
    [Test]
    public async Task Should_only_change_the_permission_in_the_overwrite(
        [ValueSource(nameof(AllBitsExceptAdministrator))]
        DiscordPermission permission,
        [Values(GuildId, RoleId, BotUserId)] ulong targetId
    )
    {
        // Arrange
        const DiscordPermission everythingExceptAdministrator = ~DiscordPermission.Administrator;

        // Act
        SetupGuild();
        SetupChannel(Overwrite(targetId, permission));
        var allowed = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        SetupGuild(Role(GuildId, everythingExceptAdministrator));
        SetupChannel(Overwrite(targetId, deny: permission));
        var denied = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(allowed, permission);
        ShouldHavePermissions(denied, everythingExceptAdministrator & ~permission);
    }

    [Test]
    public async Task Should_not_treat_an_administrator_overwrite_as_administrator()
    {
        // Arrange
        SetupGuild(Role(GuildId, DiscordPermission.ViewChannel));
        SetupChannel(Overwrite(BotUserId, DiscordPermission.Administrator, DiscordPermission.ViewChannel));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.Administrator);
    }

    [Test]
    public async Task Should_ignore_an_administrator_role_the_bot_does_not_have()
    {
        // Arrange
        SetupGuild(Role(GuildId, DiscordPermission.ViewChannel), Role(UnassignedRoleId, DiscordPermission.Administrator));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.ViewChannel);
    }

    [Test]
    public async Task Should_not_treat_the_application_id_as_the_guild_owner()
    {
        // Arrange
        SetupGuild(ApplicationId, Role(GuildId, DiscordPermission.ViewChannel));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.ViewChannel);
    }

    [Test]
    public async Task Should_not_need_the_channel_for_an_administrator()
    {
        // Arrange
        SetupGuild(Role(RoleId, DiscordPermission.Administrator));
        SetupChannelError(new ErrorResult("Internal Server Error"));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, AllPermissions);
        _restChannel.Verify(x => x.GetChannelAsync(It.IsAny<ulong>(), default), Times.Never);
    }

    [Test]
    public async Task Should_only_use_everyone_for_a_bot_without_roles()
    {
        // Arrange
        SetupGuild(Role(GuildId, DiscordPermission.ViewChannel | DiscordPermission.Connect), Role(RoleId, DiscordPermission.BanMembers));
        SetupMember();
        SetupChannel(
            Overwrite(GuildId, DiscordPermission.SendMessages, DiscordPermission.Connect),
            Overwrite(RoleId, DiscordPermission.Speak, DiscordPermission.ViewChannel)
        );

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        ShouldHavePermissions(result, DiscordPermission.ViewChannel | DiscordPermission.SendMessages);
    }

    [Test]
    public async Task Should_return_the_error_when_the_guild_is_unavailable()
    {
        // Arrange
        var error = new ErrorResult("Unknown Guild");
        _restGuild.Setup(x => x.GetGuildAsync(GuildId, false, default)).ReturnsAsync(Result<IDiscordGuild>.FromError(null, error));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        result.ErrorResult.ShouldBe(error);
        result.Entity.ShouldBeNull();
    }

    [Test]
    public async Task Should_return_the_error_when_the_bot_is_not_a_member()
    {
        // Arrange
        SetupGuild(Role(GuildId, DiscordPermission.ViewChannel));
        var error = new ErrorResult("Unknown Member");
        _restGuild.Setup(x => x.GetGuildMemberAsync(GuildId, BotUserId, default)).ReturnsAsync(Result<IDiscordGuildMember>.FromError(null, error));

        // Act
        var result = await _calculator.CalculatePermissionAsync(GuildId, ChannelId);

        // Assert
        result.ErrorResult.ShouldBe(error);
        result.Entity.ShouldBeNull();
    }

    private static IEnumerable<DiscordPermission> AllBitsExceptAdministrator()
    {
        return Enumerable.Range(0, 64)
            .Select(bit => (DiscordPermission)(1UL << bit))
            .Where(permission => permission != DiscordPermission.Administrator);
    }

    private static void ShouldHavePermissions(Result<DiscordPermission?> result, DiscordPermission expected)
    {
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldBe(expected);
    }

    private static DiscordGuildRoleData Role(ulong id, DiscordPermission permissions, string name = "role")
    {
        return new DiscordGuildRoleData { Id = id, Name = name, Permissions = permissions };
    }

    private static DiscordOverwriteData Overwrite(ulong targetId, DiscordPermission allow = DiscordPermission.None, DiscordPermission deny = DiscordPermission.None)
    {
        return new DiscordOverwriteData { TargetId = targetId, Allow = allow, Deny = deny };
    }

    private void SetupGuild(params DiscordGuildRoleData[] roles)
    {
        SetupGuild(OwnerId, roles);
    }

    private void SetupGuild(ulong ownerId, params DiscordGuildRoleData[] roles)
    {
        var guild = new DiscordGuild(new DiscordGuildData { Id = GuildId, OwnerId = ownerId, Roles = roles });
        _restGuild.Setup(x => x.GetGuildAsync(GuildId, false, default)).ReturnsAsync(Result<IDiscordGuild>.FromSuccess(guild));
    }

    private void SetupMember(params ulong[] roles)
    {
        var member = new DiscordGuildMember(new DiscordGuildMemberData { Roles = roles });
        _restGuild.Setup(x => x.GetGuildMemberAsync(GuildId, BotUserId, default)).ReturnsAsync(Result<IDiscordGuildMember>.FromSuccess(member));
    }

    private void SetupChannel(params DiscordOverwriteData[] overwrites)
    {
        SetupChannel(false, overwrites);
    }

    private void SetupChannel(bool reversed, params DiscordOverwriteData[] overwrites)
    {
        IEnumerable<DiscordOverwriteData> orderedOverwrites = reversed ? overwrites.Reverse().ToList() : overwrites;
        var channel = new DiscordChannel(new DiscordChannelData { PermissionOverwrites = orderedOverwrites });
        _restChannel.Setup(x => x.GetChannelAsync(ChannelId, default)).ReturnsAsync(Result<IDiscordChannel>.FromSuccess(channel));
    }

    private void SetupChannelError(ErrorResult error)
    {
        _restChannel.Setup(x => x.GetChannelAsync(ChannelId, default)).ReturnsAsync(Result<IDiscordChannel>.FromError(null, error));
    }
}