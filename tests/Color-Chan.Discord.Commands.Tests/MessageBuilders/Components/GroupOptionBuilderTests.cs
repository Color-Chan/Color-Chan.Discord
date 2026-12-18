using System;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class GroupOptionBuilderTests
{
    [Test]
    public void Should_build_option()
    {
        // Arrange
        var builder = new GroupOptionBuilder()
            .WithValue("red")
            .WithLabel("Red")
            .WithDescription("The color red")
            .WithDefault(true);

        // Act
        var option = builder.Build();

        // Assert
        option.Value.ShouldBe("red");
        option.Label.ShouldBe("Red");
        option.Description.ShouldBe("The color red");
        option.Default.ShouldBe(true);
        option.Emoji.ShouldBeNull();
    }

    [Test]
    public void Should_leave_optional_fields_unset()
    {
        // Arrange
        var builder = new GroupOptionBuilder().WithValue("red").WithLabel("Red");

        // Act
        var option = builder.Build();

        // Assert
        option.Description.ShouldBeNull();
        option.Default.ShouldBeNull();
    }

    [Test]
    public void Should_accept_max_length_fields()
    {
        // Arrange
        var text = new string('a', 100);
        var builder = new GroupOptionBuilder().WithValue(text).WithLabel(text).WithDescription(text);

        // Act
        var option = builder.Build();

        // Assert
        option.Value.Length.ShouldBe(100);
        option.Label.Length.ShouldBe(100);
        option.Description.ShouldNotBeNull().Length.ShouldBe(100);
    }

    [Test]
    public void Should_accept_empty_description()
    {
        // Arrange
        var builder = new GroupOptionBuilder().WithValue("a").WithLabel("A").WithDescription(string.Empty);

        // Act
        var option = builder.Build();

        // Assert
        option.Description.ShouldBe(string.Empty);
    }

    [Test]
    public void Should_throw_for_empty_value()
    {
        // Arrange
        var builder = new GroupOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithValue(string.Empty));
    }

    [Test]
    public void Should_throw_for_too_long_value()
    {
        // Arrange
        var builder = new GroupOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithValue(new string('a', 101)));
    }

    [Test]
    public void Should_throw_for_empty_label()
    {
        // Arrange
        var builder = new GroupOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithLabel(string.Empty));
    }

    [Test]
    public void Should_throw_for_too_long_label()
    {
        // Arrange
        var builder = new GroupOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithLabel(new string('a', 101)));
    }

    [Test]
    public void Should_throw_for_too_long_description()
    {
        // Arrange
        var builder = new GroupOptionBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithDescription(new string('a', 101)));
    }

    [Test]
    public void Should_throw_when_value_is_not_set()
    {
        // Arrange
        var builder = new GroupOptionBuilder().WithLabel("Red");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_label_is_not_set()
    {
        // Arrange
        var builder = new GroupOptionBuilder().WithValue("red");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }
}
