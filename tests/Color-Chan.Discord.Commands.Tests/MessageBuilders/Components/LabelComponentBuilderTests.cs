using System;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class LabelComponentBuilderTests
{
    [Test]
    public void Should_build_label()
    {
        // Arrange
        var textInput = new TextInputComponentBuilder().WithCustomId("name").WithStyle(DiscordTextInputStyle.Short).Build();
        var builder = new LabelComponentBuilder()
            .WithLabel("Name")
            .WithDescription("Your name")
            .WithComponent(textInput);

        // Act
        var component = builder.Build();

        // Assert
        component.Type.ShouldBe(DiscordComponentType.Label);
        component.Label.ShouldBe("Name");
        component.Description.ShouldBe("Your name");
        component.Component.ShouldBe(textInput);
    }

    [TestCase("")]
    [TestCase("This label is way too long for a discord label")]
    public void Should_throw_when_label_is_invalid(string label)
    {
        // Arrange
        var builder = new LabelComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithLabel(label));
    }

    [Test]
    public void Should_throw_when_description_is_too_long()
    {
        // Arrange
        var builder = new LabelComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithDescription(new string('a', 101)));
    }

    [Test]
    public void Should_throw_when_component_is_not_set()
    {
        // Arrange
        var builder = new LabelComponentBuilder().WithLabel("Name");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }
}