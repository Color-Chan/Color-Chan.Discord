using System;
using Color_Chan.Discord.Commands.Extensions;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using FluentAssertions;
using NUnit.Framework;

namespace Color_Chan.Discord.Commands.Tests.Extensions;

[TestFixture]
public class InteractionDeferSettingsExtensionsTests
{
    [TestCase(InteractionDeferMode.ChannelMessage, DiscordInteractionCallbackType.DeferredChannelMessageWithSource)]
    [TestCase(InteractionDeferMode.UpdateMessage, DiscordInteractionCallbackType.DeferredUpdateMessage)]
    public void Should_map_defer_mode_to_deferred_callback_type(InteractionDeferMode mode, DiscordInteractionCallbackType expected)
    {
        // Act
        var response = new InteractionDeferSettings(mode).ToDeferResponse();

        // Assert
        response!.Type.Should().Be(expected);
        response.Data.Should().BeNull();
    }

    [Test]
    public void Should_set_ephemeral_flag_when_ephemeral()
    {
        // Act
        var response = new InteractionDeferSettings(InteractionDeferMode.ChannelMessage, true).ToDeferResponse();

        // Assert
        response!.Type.Should().Be(DiscordInteractionCallbackType.DeferredChannelMessageWithSource);
        response.Data!.Flags.Should().Be(DiscordMessageFlags.Ephemeral);
    }

    [Test]
    public void Should_not_defer_when_mode_is_none()
    {
        // Act
        var response = default(InteractionDeferSettings).ToDeferResponse();

        // Assert
        response.Should().BeNull();
    }

    [Test]
    public void Should_throw_for_unknown_mode()
    {
        // Arrange
        var settings = new InteractionDeferSettings((InteractionDeferMode)42);

        // Act
        var act = () => settings.ToDeferResponse();

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
