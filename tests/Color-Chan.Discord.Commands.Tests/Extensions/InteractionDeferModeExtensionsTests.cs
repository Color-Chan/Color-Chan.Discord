using System;
using Color_Chan.Discord.Commands.Extensions;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using FluentAssertions;
using NUnit.Framework;

namespace Color_Chan.Discord.Commands.Tests.Extensions;

[TestFixture]
public class InteractionDeferModeExtensionsTests
{
    [TestCase(InteractionDeferMode.ChannelMessage, DiscordInteractionCallbackType.DeferredChannelMessageWithSource)]
    [TestCase(InteractionDeferMode.UpdateMessage, DiscordInteractionCallbackType.DeferredUpdateMessage)]
    public void Should_map_defer_mode_to_deferred_callback_type(InteractionDeferMode mode, DiscordInteractionCallbackType expected)
    {
        // Act
        var callbackType = mode.ToDeferCallbackType();

        // Assert
        callbackType.Should().Be(expected);
    }

    [Test]
    public void Should_not_defer_when_mode_is_none()
    {
        // Act
        var callbackType = InteractionDeferMode.None.ToDeferCallbackType();

        // Assert
        callbackType.Should().BeNull();
    }

    [Test]
    public void Should_throw_for_unknown_mode()
    {
        // Arrange
        const InteractionDeferMode unknown = (InteractionDeferMode)42;

        // Act
        var act = () => unknown.ToDeferCallbackType();

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}