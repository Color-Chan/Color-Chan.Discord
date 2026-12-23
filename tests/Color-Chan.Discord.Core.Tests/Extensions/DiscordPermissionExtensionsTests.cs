using System;
using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Extensions;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Extensions;

[TestFixture]
public class DiscordPermissionExtensionsTests
{
    [TestCase(DiscordPermission.Administrator | DiscordPermission.BanMembers)]
    [TestCase(DiscordPermission.ViewCreatorMonetizationAnalytics)]
    [TestCase(DiscordPermission.CreateGuildExpressions)]
    [TestCase(DiscordPermission.ModerateMembers)]
    [TestCase(DiscordPermission.ManageNicknames)]
    [TestCase(DiscordPermission.ViewAuditLog)]
    [TestCase(DiscordPermission.KickMembers | DiscordPermission.ManageGuild | DiscordPermission.ViewGuildInsights)]
    public void HasChannelPermissions_should_not_detect_channel_perm(DiscordPermission permission)
    {
        // Act
        var result = permission.HasChannelPermissions();

        // Assert
        result.ShouldBeFalse();
    }

    [TestCase(DiscordPermission.ManageChannels)]
    [TestCase(DiscordPermission.ManageRoles)]
    [TestCase(DiscordPermission.ManageEvents)]
    [TestCase(DiscordPermission.UseSoundboard)]
    [TestCase(DiscordPermission.CreateEvents)]
    [TestCase(DiscordPermission.UseExternalSounds)]
    [TestCase(DiscordPermission.SendVoiceMessages)]
    [TestCase(DiscordPermission.SetVoiceChannelStatus)]
    [TestCase(DiscordPermission.SendPolls)]
    [TestCase(DiscordPermission.UseExternalApps)]
    [TestCase(DiscordPermission.PinMessages)]
    [TestCase(DiscordPermission.BypassSlowmode)]
    [TestCase(DiscordPermission.AddReactions)]
    [TestCase(DiscordPermission.ManageMessages)]
    [TestCase(DiscordPermission.MuteMembers)]
    [TestCase(DiscordPermission.CreatePublicThreads)]
    [TestCase(DiscordPermission.CreatePrivateThreads)]
    [TestCase(DiscordPermission.MoveMembers)]
    [TestCase(DiscordPermission.UseVoiceActivity)]
    [TestCase(DiscordPermission.PrioritySpeaker)]
    [TestCase(DiscordPermission.ManageThreads | DiscordPermission.KickMembers)]
    [TestCase(DiscordPermission.UseExternalStickers | DiscordPermission.ManageWebhooks)]
    [TestCase(DiscordPermission.SendTtsMessages | DiscordPermission.ManageGuild)]
    [TestCase(DiscordPermission.Connect | DiscordPermission.BanMembers | DiscordPermission.ManageThreads)]
    [TestCase(DiscordPermission.Administrator | DiscordPermission.BanMembers | DiscordPermission.Stream)]
    [TestCase(DiscordPermission.ChangeNickname | DiscordPermission.PrioritySpeaker)]
    [TestCase(DiscordPermission.KickMembers | DiscordPermission.ManageGuild | DiscordPermission.ViewGuildInsights | DiscordPermission.AttachFiles)]
    [TestCase(
        DiscordPermission.KickMembers |
        DiscordPermission.ManageGuild |
        DiscordPermission.ViewGuildInsights |
        DiscordPermission.ChangeNickname |
        DiscordPermission.Administrator |
        DiscordPermission.BanMembers |
        DiscordPermission.ManageGuild |
        DiscordPermission.ViewAuditLog |
        DiscordPermission.ManageGuildExpressions |
        DiscordPermission.SendMessages
    )]
    public void HasChannelPermissions_should_detect_channel_perm(DiscordPermission permission)
    {
        // Act
        var result = permission.HasChannelPermissions();

        // Assert
        result.ShouldBeTrue();
    }

    [Test]
    public void ToReadableString_should_return_a_unique_text_for_every_permission()
    {
        // Arrange
        var permissions = Enum.GetValues<DiscordPermission>();

        // Act
        var texts = permissions.Select(permission => permission.ToReadableString()).ToList();

        // Assert
        texts.ShouldAllBe(text => !string.IsNullOrWhiteSpace(text));
        texts.ShouldBeUnique();
    }
}