using System;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Exceptions;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Services.Implementations.Builders;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders;

[TestFixture]
public class InteractionDeferSettingsFactoryTests
{
    private static readonly MethodInfo Method = typeof(InteractionDeferSettingsFactoryTests).GetMethod(nameof(Should_reject_update_message_for_slash_commands))!;

    [TestCase(InteractionDeferMode.None, false)]
    [TestCase(InteractionDeferMode.ChannelMessage, false)]
    [TestCase(InteractionDeferMode.ChannelMessage, true)]
    public void Should_accept_valid_slash_command_settings(InteractionDeferMode mode, bool ephemeral)
    {
        // Arrange
        var attribute = new SlashCommandAttribute("ping", "Pong!") { Defer = mode, Ephemeral = ephemeral };

        // Act
        var settings = InteractionDeferSettingsFactory.ForSlashCommand(attribute, Method);

        // Assert
        settings.ShouldBe(new InteractionDeferSettings(mode, ephemeral));
    }

    [Test]
    public void Should_reject_update_message_for_slash_commands()
    {
        // Arrange
        var attribute = new SlashCommandAttribute("ping", "Pong!") { Defer = InteractionDeferMode.UpdateMessage };

        // Act
        Action act = () => InteractionDeferSettingsFactory.ForSlashCommand(attribute, Method);

        // Assert
        Should.Throw<InvalidInteractionDeferException>(act).Message.ShouldContain(Method.Name, Case.Sensitive);
    }

    [TestCase(InteractionDeferMode.None)]
    [TestCase(InteractionDeferMode.UpdateMessage)]
    public void Should_reject_ephemeral_without_channel_message(InteractionDeferMode mode)
    {
        // Arrange
        var attribute = new ComponentAttribute("button", DiscordComponentType.Button) { Defer = mode, Ephemeral = true };

        // Act
        Action act = () => InteractionDeferSettingsFactory.ForComponent(attribute, Method);

        // Assert
        Should.Throw<InvalidInteractionDeferException>(act).Message.ShouldContain(Method.Name, Case.Sensitive);
    }

    [TestCase(InteractionDeferMode.UpdateMessage, false)]
    [TestCase(InteractionDeferMode.ChannelMessage, true)]
    public void Should_accept_valid_component_settings(InteractionDeferMode mode, bool ephemeral)
    {
        // Arrange
        var attribute = new ComponentAttribute("button", DiscordComponentType.Button) { Defer = mode, Ephemeral = ephemeral };

        // Act
        var settings = InteractionDeferSettingsFactory.ForComponent(attribute, Method);

        // Assert
        settings.ShouldBe(new InteractionDeferSettings(mode, ephemeral));
    }
}
