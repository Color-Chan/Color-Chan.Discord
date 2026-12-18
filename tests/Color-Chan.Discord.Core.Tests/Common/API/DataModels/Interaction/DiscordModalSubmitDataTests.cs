using System.Linq;
using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Extensions;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels.Interaction;

[TestFixture]
public class DiscordModalSubmitDataTests
{
    private const string ModalSubmitJson = """
                                           {
                                             "id": "999999999999",
                                             "application_id": "999999999999",
                                             "type": 5,
                                             "data": {
                                               "custom_id": "feedback;42",
                                               "components": [
                                                 {
                                                   "type": 10,
                                                   "id": 1
                                                 },
                                                 {
                                                   "type": 18,
                                                   "id": 2,
                                                   "component": {
                                                     "type": 4,
                                                     "id": 3,
                                                     "custom_id": "feedback_text",
                                                     "value": "It is great"
                                                   }
                                                 },
                                                 {
                                                   "type": 1,
                                                   "id": 4,
                                                   "components": [
                                                     {
                                                       "type": 4,
                                                       "id": 5,
                                                       "custom_id": "legacy_text",
                                                       "value": ""
                                                     }
                                                   ]
                                                 },
                                                 {
                                                   "type": 18,
                                                   "id": 6,
                                                   "component": {
                                                     "type": 3,
                                                     "id": 7,
                                                     "custom_id": "color",
                                                     "values": ["red", "blue"]
                                                   }
                                                 },
                                                 {
                                                   "type": 18,
                                                   "id": 8,
                                                   "component": {
                                                     "type": 23,
                                                     "id": 9,
                                                     "custom_id": "agree",
                                                     "value": true
                                                   }
                                                 },
                                                 {
                                                   "type": 18,
                                                   "id": 10,
                                                   "component": {
                                                     "type": 28,
                                                     "id": 11,
                                                     "custom_id": "favorite_color",
                                                     "value": 16711680
                                                   }
                                                 },
                                                 {
                                                   "type": 18,
                                                   "id": 12,
                                                   "component": {
                                                     "type": 28,
                                                     "id": 13,
                                                     "custom_id": "optional_color",
                                                     "value": null
                                                   }
                                                 }
                                               ]
                                             },
                                             "token": "TOKEN",
                                             "version": 1
                                           }
                                           """;

    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions().RegisterJsonOptions();

    [Test]
    public void Should_deserialize_submitted_text_input_in_label()
    {
        // Act
        var interaction = JsonSerializer.Deserialize<DiscordInteractionData>(ModalSubmitJson, _jsonOptions)!;

        // Assert
        interaction.RequestType.ShouldBe(DiscordInteractionRequestType.ModalSubmit);
        interaction.Data!.CustomId.ShouldBe("feedback;42");
        var textInput = interaction.Data.Components!.ElementAt(1).Component!;
        textInput.Type.ShouldBe(DiscordComponentType.TextInput);
        textInput.CustomId.ShouldBe("feedback_text");
        textInput.Value.ShouldNotBeNull().AsString().ShouldBe("It is great");
    }

    [Test]
    public void Should_deserialize_submitted_text_input_in_action_row()
    {
        // Act
        var interaction = JsonSerializer.Deserialize<DiscordInteractionData>(ModalSubmitJson, _jsonOptions)!;

        // Assert
        var textInput = interaction.Data!.Components!.ElementAt(2).ChildComponents!.Single();
        textInput.CustomId.ShouldBe("legacy_text");
        textInput.Value.ShouldNotBeNull().AsString().ShouldBe("");
    }

    [Test]
    public void Should_deserialize_submitted_select_values()
    {
        // Act
        var interaction = JsonSerializer.Deserialize<DiscordInteractionData>(ModalSubmitJson, _jsonOptions)!;

        // Assert
        interaction.Data!.Components!.ElementAt(3).Component!.Values.ShouldBe(new[] { "red", "blue" });
    }

    [Test]
    public void Should_deserialize_non_string_values()
    {
        // Act
        var interaction = JsonSerializer.Deserialize<DiscordInteractionData>(ModalSubmitJson, _jsonOptions)!;

        // Assert
        var components = interaction.Data!.Components!.ToList();
        components[4].Component!.Value.ShouldNotBeNull().AsBoolean().ShouldBe(true);
        components[5].Component!.Value.ShouldNotBeNull().AsInt32().ShouldBe(16711680);
        components[6].Component!.Value.ShouldBeNull();
    }

    [Test]
    public void Should_read_style_as_button_and_text_input_style()
    {
        // Act
        var button = JsonSerializer.Deserialize<DiscordComponentData>("""{ "type": 2, "style": 4 }""", _jsonOptions)!;
        var textInput = JsonSerializer.Deserialize<DiscordComponentData>("""{ "type": 4, "style": 2 }""", _jsonOptions)!;

        // Assert
        button.ButtonStyle.ShouldBe(DiscordButtonStyle.Danger);
        textInput.TextInputStyle.ShouldBe(DiscordTextInputStyle.Paragraph);
    }

    [Test]
    public void Should_write_button_style_as_style()
    {
        // Arrange
        var button = new DiscordComponentData { Type = DiscordComponentType.Button, ButtonStyle = DiscordButtonStyle.Success };

        // Act
        var json = JsonSerializer.Serialize(button, _jsonOptions);

        // Assert
        json.ShouldBe("""{"type":2,"style":3}""");
    }
}