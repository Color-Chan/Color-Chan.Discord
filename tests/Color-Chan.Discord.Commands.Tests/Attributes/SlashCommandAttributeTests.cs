using System;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Models;
using FluentAssertions;
using NUnit.Framework;

namespace Color_Chan.Discord.Commands.Tests.Attributes;

[TestFixture]
public class SlashCommandAttributeTests
{
    [TestCase(InteractionDeferMode.None)]
    [TestCase(InteractionDeferMode.ChannelMessage)]
    public void Should_accept_defer_modes_valid_for_commands(InteractionDeferMode mode)
    {
        // Act
        var attribute = new SlashCommandAttribute("ping", "Pong!") { Defer = mode };

        // Assert
        attribute.Defer.Should().Be(mode);
    }

    [Test]
    public void Should_reject_update_message_defer_mode()
    {
        // Act
        var act = () => new SlashCommandAttribute("ping", "Pong!") { Defer = InteractionDeferMode.UpdateMessage };

        // Assert
        act.Should().Throw<ArgumentException>();
    }
}