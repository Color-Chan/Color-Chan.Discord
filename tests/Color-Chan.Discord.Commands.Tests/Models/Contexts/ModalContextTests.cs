using System.Drawing;
using System.Text.Json;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Rest.Models.Interaction;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Models.Contexts;

[TestFixture]
public class ModalContextTests
{
    [Test]
    public void Should_get_text_input_value_inside_label()
    {
        // Arrange
        var context = CreateContext(
            new DiscordComponentData { Type = DiscordComponentType.TextDisplay, Id = 1 },
            new DiscordComponentData
            {
                Type = DiscordComponentType.Label,
                Component = new DiscordComponentData { Type = DiscordComponentType.TextInput, CustomId = "name", Value = DiscordComponentValue.FromString("Color-Chan") }
            }
        );

        // Act
        var value = context.GetTextInputValue("name");

        // Assert
        value.ShouldBe("Color-Chan");
    }

    [Test]
    public void Should_get_text_input_value_inside_action_row()
    {
        // Arrange
        var context = CreateContext(
            new DiscordComponentData
            {
                Type = DiscordComponentType.ActionRow,
                ChildComponents = [new DiscordComponentData { Type = DiscordComponentType.TextInput, CustomId = "name", Value = DiscordComponentValue.FromString("Color-Chan") }]
            }
        );

        // Act
        var value = context.GetTextInputValue("name");

        // Assert
        value.ShouldBe("Color-Chan");
    }

    [Test]
    public void Should_return_empty_string_for_empty_optional_text_input()
    {
        // Arrange
        var context = CreateContext(
            new DiscordComponentData
            {
                Type = DiscordComponentType.Label,
                Component = new DiscordComponentData { Type = DiscordComponentType.TextInput, CustomId = "name", Value = DiscordComponentValue.FromString("") }
            }
        );

        // Act
        var value = context.GetTextInputValue("name");

        // Assert
        value.ShouldBe("");
    }

    [Test]
    public void Should_return_null_when_text_input_does_not_exist()
    {
        // Arrange
        var context = CreateContext(
            new DiscordComponentData
            {
                Type = DiscordComponentType.Label,
                Component = new DiscordComponentData { Type = DiscordComponentType.TextInput, CustomId = "name", Value = DiscordComponentValue.FromString("Color-Chan") }
            }
        );

        // Act
        var value = context.GetTextInputValue("unknown");

        // Assert
        value.ShouldBeNull();
    }

    [Test]
    public void Should_return_null_when_modal_has_no_components()
    {
        // Arrange
        var context = CreateContext();

        // Act
        var value = context.GetTextInputValue("name");

        // Assert
        value.ShouldBeNull();
    }

    [Test]
    public void Should_get_color_picker_value_inside_label()
    {
        // Arrange
        var context = CreateContext(CreateColorPickerLabel("color", "16711680"));

        // Act
        var color = context.GetColorPickerValue("color");

        // Assert
        color.ShouldNotBeNull().ToArgb().ShouldBe(Color.Red.ToArgb());
    }

    [Test]
    public void Should_return_null_for_empty_optional_color_picker()
    {
        // Arrange
        var context = CreateContext(CreateColorPickerLabel("color", "null"));

        // Act
        var color = context.GetColorPickerValue("color");

        // Assert
        color.ShouldBeNull();
    }

    [Test]
    public void Should_return_null_when_color_picker_does_not_exist()
    {
        // Arrange
        var context = CreateContext(CreateColorPickerLabel("color", "16711680"));

        // Act
        var color = context.GetColorPickerValue("unknown");

        // Assert
        color.ShouldBeNull();
    }

    private static DiscordComponentData CreateColorPickerLabel(string customId, string valueJson)
    {
        var value = JsonSerializer.Deserialize<DiscordComponentValue?>(valueJson);

        return new DiscordComponentData
        {
            Type = DiscordComponentType.Label,
            Component = new DiscordComponentData { Type = DiscordComponentType.ColorPicker, CustomId = customId, Value = value }
        };
    }

    private static ModalContext CreateContext(params DiscordComponentData[] components)
    {
        return new ModalContext
        {
            Data = new DiscordInteractionRequest(
                new DiscordInteractionRequestData
                {
                    CustomId = "modal",
                    Components = components.Length == 0 ? null : components
                }
            )
        };
    }
}