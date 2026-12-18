using System;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Rest.Models;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class SelectOptionBuilderTests
{
    [Test]
    public void Should_build_select_option()
    {
        // Arrange
        var emoji = new DiscordEmoji(new DiscordEmojiData { Id = 123, Name = "red" });
        var builder = new SelectOptionBuilder()
            .WithLabel("Red")
            .WithValue("red")
            .WithDescription("The color red")
            .WithEmoji(emoji)
            .WithDefault(true);

        // Act
        var option = builder.Build();

        // Assert
        option.Label.ShouldBe("Red");
        option.Value.ShouldBe("red");
        option.Description.ShouldBe("The color red");
        option.Emoji.ShouldBe(emoji);
        option.Default.ShouldBe(true);
    }

    [Test]
    public void Should_leave_optional_fields_unset()
    {
        // Arrange
        var builder = new SelectOptionBuilder().WithLabel("Red").WithValue("red");

        // Act
        var option = builder.Build();

        // Assert
        option.Description.ShouldBeNull();
        option.Emoji.ShouldBeNull();
        option.Default.ShouldBeNull();
    }

    [Test]
    public void Should_accept_max_length_fields()
    {
        // Arrange
        var builder = new SelectOptionBuilder()
            .WithLabel(new string('a', 100))
            .WithValue(new string('b', 100))
            .WithDescription(new string('c', 100));

        // Act
        var option = builder.Build();

        // Assert
        option.Label.Length.ShouldBe(100);
        option.Value.Length.ShouldBe(100);
        option.Description.ShouldNotBeNull().Length.ShouldBe(100);
    }

    [Test]
    public void Should_throw_for_empty_label()
    {
        // Arrange
        var builder = new SelectOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithLabel(string.Empty));
    }

    [Test]
    public void Should_throw_for_too_long_label()
    {
        // Arrange
        var builder = new SelectOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithLabel(new string('a', 101)));
    }

    [Test]
    public void Should_throw_for_empty_value()
    {
        // Arrange
        var builder = new SelectOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithValue(string.Empty));
    }

    [Test]
    public void Should_throw_for_too_long_value()
    {
        // Arrange
        var builder = new SelectOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithValue(new string('a', 101)));
    }

    [Test]
    public void Should_throw_for_too_long_description()
    {
        // Arrange
        var builder = new SelectOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithDescription(new string('a', 101)));
    }

    [Test]
    public void Should_throw_when_label_is_not_set()
    {
        // Arrange
        var builder = new SelectOptionBuilder().WithValue("red");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_value_is_not_set()
    {
        // Arrange
        var builder = new SelectOptionBuilder().WithLabel("Red");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }
}
