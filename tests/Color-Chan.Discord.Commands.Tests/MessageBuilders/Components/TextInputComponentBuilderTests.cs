using System;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class TextInputComponentBuilderTests
{
    [Test]
    public void Should_build_text_input()
    {
        // Arrange
        var builder = new TextInputComponentBuilder()
            .WithCustomId("name")
            .WithStyle(DiscordTextInputStyle.Short)
            .WithMinLength(1)
            .WithMaxLength(20)
            .WithRequired(false)
            .WithValue("value")
            .WithPlaceholder("placeholder");

        // Act
        var component = builder.Build();

        // Assert
        component.Type.ShouldBe(DiscordComponentType.TextInput);
        component.CustomId.ShouldBe("name");
        component.TextInputStyle.ShouldBe(DiscordTextInputStyle.Short);
        component.ButtonStyle.ShouldBeNull();
        component.MinLength.ShouldBe(1);
        component.MaxLength.ShouldBe(20);
        component.Required.ShouldBe(false);
        component.Value.ShouldNotBeNull().AsString().ShouldBe("value");
        component.Placeholder.ShouldBe("placeholder");
    }

    [Test]
    public void Should_write_text_input_style_as_style()
    {
        // Arrange
        var component = new TextInputComponentBuilder().WithCustomId("name").WithStyle(DiscordTextInputStyle.Paragraph).Build();

        // Act
        var data = component.ToDataModel();

        // Assert
        data.Style.ShouldBe(2);
    }

    [TestCase(-1)]
    [TestCase(4001)]
    public void Should_throw_when_min_length_is_out_of_range(int minLength)
    {
        // Arrange
        var builder = new TextInputComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithMinLength(minLength));
    }

    [TestCase(0)]
    [TestCase(4001)]
    public void Should_throw_when_max_length_is_out_of_range(int maxLength)
    {
        // Arrange
        var builder = new TextInputComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithMaxLength(maxLength));
    }

    [Test]
    public void Should_throw_when_placeholder_is_too_long()
    {
        // Arrange
        var builder = new TextInputComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithPlaceholder(new string('a', 101)));
    }

    [Test]
    public void Should_throw_when_min_length_is_larger_than_max_length()
    {
        // Arrange
        var builder = new TextInputComponentBuilder()
            .WithCustomId("name")
            .WithStyle(DiscordTextInputStyle.Short)
            .WithMinLength(10)
            .WithMaxLength(5);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_style_is_not_set()
    {
        // Arrange
        var builder = new TextInputComponentBuilder().WithCustomId("name");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_value_is_longer_than_max_length()
    {
        // Arrange
        var builder = new TextInputComponentBuilder()
            .WithCustomId("name")
            .WithStyle(DiscordTextInputStyle.Short)
            .WithMaxLength(10)
            .WithValue(new string('a', 11));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_value_is_shorter_than_min_length()
    {
        // Arrange
        var builder = new TextInputComponentBuilder()
            .WithCustomId("name")
            .WithStyle(DiscordTextInputStyle.Short)
            .WithMinLength(5)
            .WithValue("abc");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [TestCase(5)]
    [TestCase(10)]
    public void Should_build_when_value_length_is_within_bounds(int length)
    {
        // Arrange
        var builder = new TextInputComponentBuilder()
            .WithCustomId("name")
            .WithStyle(DiscordTextInputStyle.Short)
            .WithMinLength(5)
            .WithMaxLength(10)
            .WithValue(new string('a', length));

        // Act
        var component = builder.Build();

        // Assert
        component.Value.ShouldNotBeNull().AsString()!.Length.ShouldBe(length);
    }
}