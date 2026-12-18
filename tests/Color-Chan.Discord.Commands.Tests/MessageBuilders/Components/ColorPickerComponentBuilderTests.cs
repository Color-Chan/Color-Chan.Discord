using System;
using System.Drawing;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class ColorPickerComponentBuilderTests
{
    [Test]
    public void Should_build_color_picker()
    {
        // Arrange
        var builder = new ColorPickerComponentBuilder()
            .WithId(5)
            .WithCustomId("color")
            .WithRequired(false)
            .WithDefaultColor(Color.FromArgb(0x12, 0x34, 0x56));

        // Act
        var component = builder.Build();

        // Assert
        component.Id.ShouldBe(5);
        component.Type.ShouldBe(DiscordComponentType.ColorPicker);
        component.CustomId.ShouldBe("color");
        component.Required.ShouldBe(false);
        component.Default.ShouldNotBeNull().AsInt32().ShouldBe(0x123456);
        component.Value.ShouldBeNull();
    }

    [Test]
    public void Should_leave_optional_fields_unset()
    {
        // Act
        var component = new ColorPickerComponentBuilder().WithCustomId("color").Build();

        // Assert
        component.Required.ShouldBeNull();
        component.Default.ShouldBeNull();
    }

    [Test]
    public void Should_ignore_alpha_of_default_color()
    {
        // Act
        var component = new ColorPickerComponentBuilder()
            .WithCustomId("color")
            .WithDefaultColor(Color.FromArgb(128, 0x12, 0x34, 0x56))
            .Build();

        // Assert
        component.Default.ShouldNotBeNull().AsInt32().ShouldBe(0x123456);
    }

    [Test]
    public void Should_map_default_to_data_model()
    {
        // Arrange
        var component = new ColorPickerComponentBuilder().WithCustomId("color").WithDefaultColor(Color.Red).Build();

        // Act
        var data = component.ToDataModel();

        // Assert
        data.Type.ShouldBe(DiscordComponentType.ColorPicker);
        data.Default.ShouldNotBeNull().AsInt32().ShouldBe(0xFF0000);
    }

    [TestCase("")]
    [TestCase(null)]
    public void Should_throw_for_empty_custom_id(string? customId)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new ColorPickerComponentBuilder().WithCustomId(customId!));
    }

    [Test]
    public void Should_throw_for_too_long_custom_id()
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new ColorPickerComponentBuilder().WithCustomId(new string('a', 101)));
    }

    [Test]
    public void Should_throw_when_custom_id_is_not_set()
    {
        // Act & Assert
        Should.Throw<ArgumentException>(() => new ColorPickerComponentBuilder().Build());
    }
}
