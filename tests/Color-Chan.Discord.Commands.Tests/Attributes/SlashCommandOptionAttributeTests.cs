using System;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Attributes;

[TestFixture]
public class SlashCommandOptionAttributeTests
{
    [TestCase(DiscordApplicationCommandOptionType.Integer)]
    [TestCase(DiscordApplicationCommandOptionType.Number)]
    public void Should_allow_min_and_max_values_for_numeric_options(DiscordApplicationCommandOptionType type)
    {
        // Act
        var attribute = new SlashCommandOptionAttribute("amount", "The amount.", type, 1, 10);

        // Assert
        attribute.MinValue.ShouldBe(1);
        attribute.MaxValue.ShouldBe(10);
    }

    [TestCase(DiscordApplicationCommandOptionType.String)]
    [TestCase(DiscordApplicationCommandOptionType.Boolean)]
    public void Should_reject_min_and_max_values_for_non_numeric_options(DiscordApplicationCommandOptionType type)
    {
        // Act
        var act = () => new SlashCommandOptionAttribute("amount", "The amount.", type, 1, 10);

        // Assert
        act.ShouldThrow<ArgumentException>();
    }
}