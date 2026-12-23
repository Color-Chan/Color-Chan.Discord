using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels;

[TestFixture]
public class DiscordPermissionTests : JsonTestBase<DiscordPermission>
{
    [TestCase(DiscordPermission.ManageGuildExpressions, 30)]
    [TestCase(DiscordPermission.ManageEvents, 33)]
    [TestCase(DiscordPermission.CreatePublicThreads, 35)]
    [TestCase(DiscordPermission.CreatePrivateThreads, 36)]
    [TestCase(DiscordPermission.ViewCreatorMonetizationAnalytics, 41)]
    [TestCase(DiscordPermission.UseSoundboard, 42)]
    [TestCase(DiscordPermission.CreateGuildExpressions, 43)]
    [TestCase(DiscordPermission.CreateEvents, 44)]
    [TestCase(DiscordPermission.UseExternalSounds, 45)]
    [TestCase(DiscordPermission.SendVoiceMessages, 46)]
    [TestCase(DiscordPermission.SetVoiceChannelStatus, 48)]
    [TestCase(DiscordPermission.SendPolls, 49)]
    [TestCase(DiscordPermission.UseExternalApps, 50)]
    [TestCase(DiscordPermission.PinMessages, 51)]
    [TestCase(DiscordPermission.BypassSlowmode, 52)]
    public void Should_use_the_bit_from_the_discord_docs(DiscordPermission permission, int bit)
    {
        // Arrange
        var expected = 1ul << bit;

        // Act
        var value = (ulong)permission;

        // Assert
        value.ShouldBe(expected);
    }
}