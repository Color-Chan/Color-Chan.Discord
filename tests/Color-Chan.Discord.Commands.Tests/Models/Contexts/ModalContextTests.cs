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

    [Test]
    public void Should_get_string_select_values()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.StringSelect, CustomId = "pick", Values = ["a", "b"] }));

        // Act
        var values = context.GetStringSelectValues("pick");

        // Assert
        values.ShouldBe(["a", "b"]);
    }

    [Test]
    public void Should_return_empty_list_when_select_sends_no_values()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.StringSelect, CustomId = "pick" }));

        // Act
        var values = context.GetStringSelectValues("pick");

        // Assert
        values.ShouldNotBeNull().ShouldBeEmpty();
    }

    [Test]
    public void Should_return_null_when_select_does_not_exist()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.StringSelect, CustomId = "pick", Values = ["a"] }));

        // Act & Assert
        context.GetStringSelectValues("unknown").ShouldBeNull();
        context.GetUserSelectValues("unknown").ShouldBeNull();
        context.GetRoleSelectValues("unknown").ShouldBeNull();
        context.GetCheckboxGroupValues("unknown").ShouldBeNull();
    }

    [Test]
    public void Should_get_user_select_values_as_ids()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.UserSelect, CustomId = "users", Values = ["123", "456"] }));

        // Act
        var values = context.GetUserSelectValues("users");

        // Assert
        values.ShouldBe([123UL, 456UL]);
    }

    [Test]
    public void Should_get_role_select_values_as_ids()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.RoleSelect, CustomId = "roles", Values = ["789"] }));

        // Act
        var values = context.GetRoleSelectValues("roles");

        // Assert
        values.ShouldBe([789UL]);
    }

    [Test]
    public void Should_skip_values_that_are_not_snowflakes()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.RoleSelect, CustomId = "roles", Values = ["789", "not-an-id", "-1"] }));

        // Act
        var values = context.GetRoleSelectValues("roles");

        // Assert
        values.ShouldBe([789UL]);
    }

    [Test]
    public void Should_get_radio_group_value()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.RadioGroup, CustomId = "size", Value = DiscordComponentValue.FromString("large") }));

        // Act
        var value = context.GetRadioGroupValue("size");

        // Assert
        value.ShouldBe("large");
    }

    [Test]
    public void Should_return_null_for_empty_optional_radio_group()
    {
        // Arrange
        var value = JsonSerializer.Deserialize<DiscordComponentValue?>("null");
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.RadioGroup, CustomId = "size", Value = value }));

        // Act & Assert
        context.GetRadioGroupValue("size").ShouldBeNull();
    }

    [Test]
    public void Should_get_checkbox_group_values()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.CheckboxGroup, CustomId = "toppings", Values = ["cheese"] }));

        // Act
        var values = context.GetCheckboxGroupValues("toppings");

        // Assert
        values.ShouldBe(["cheese"]);
    }

    [Test]
    public void Should_return_empty_list_for_checkbox_group_without_checked_options()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.CheckboxGroup, CustomId = "toppings", Values = [] }));

        // Act
        var values = context.GetCheckboxGroupValues("toppings");

        // Assert
        values.ShouldNotBeNull().ShouldBeEmpty();
    }

    [TestCase(true)]
    [TestCase(false)]
    public void Should_get_checkbox_value(bool isChecked)
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.Checkbox, CustomId = "terms", Value = DiscordComponentValue.FromBoolean(isChecked) }));

        // Act
        var value = context.GetCheckboxValue("terms");

        // Assert
        value.ShouldBe(isChecked);
    }

    [Test]
    public void Should_return_null_when_checkbox_does_not_exist()
    {
        // Arrange
        var context = CreateContext(CreateLabel(new DiscordComponentData { Type = DiscordComponentType.Checkbox, CustomId = "terms", Value = DiscordComponentValue.FromBoolean(true) }));

        // Act & Assert
        context.GetCheckboxValue("unknown").ShouldBeNull();
    }

    private static DiscordComponentData CreateLabel(DiscordComponentData component)
    {
        return new DiscordComponentData { Type = DiscordComponentType.Label, Component = component };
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