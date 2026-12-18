using System.Drawing;
using System.Text.Json;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.Converters;

[TestFixture]
public class DiscordComponentValueConverterTests
{
    [Test]
    public void Should_read_string_value()
    {
        // Act
        var value = Deserialize("""{ "value": "text" }""");

        // Assert
        value.ShouldNotBeNull().AsString().ShouldBe("text");
        value.Value.AsBoolean().ShouldBeNull();
        value.Value.AsInt32().ShouldBeNull();
    }

    [TestCase("true", true)]
    [TestCase("false", false)]
    public void Should_read_boolean_value(string json, bool expected)
    {
        // Act
        var value = Deserialize($$"""{ "value": {{json}} }""");

        // Assert
        value.ShouldNotBeNull().AsBoolean().ShouldBe(expected);
        value.Value.AsString().ShouldBeNull();
    }

    [Test]
    public void Should_read_integer_value()
    {
        // Act
        var value = Deserialize("""{ "value": 16711680 }""");

        // Assert
        value.ShouldNotBeNull().AsInt32().ShouldBe(16711680);
        value.Value.AsString().ShouldBeNull();
    }

    [Test]
    public void Should_return_null_for_number_that_does_not_fit_in_an_int()
    {
        // Act
        var value = Deserialize("""{ "value": 1.5 }""");

        // Assert
        value.ShouldNotBeNull().AsInt32().ShouldBeNull();
    }

    [Test]
    public void Should_read_null_value_as_null()
    {
        // Act
        var value = Deserialize("""{ "value": null }""");

        // Assert
        value.ShouldBeNull();
    }

    [Test]
    public void Should_keep_unknown_value_shapes()
    {
        // Act
        var value = Deserialize("""{ "value": { "nested": [1, 2] } }""");

        // Assert
        value.ShouldNotBeNull().Raw.ValueKind.ShouldBe(JsonValueKind.Object);
        value.Value.AsString().ShouldBeNull();
    }

    [TestCase("\"text\"")]
    [TestCase("true")]
    [TestCase("16711680")]
    [TestCase("{\"nested\":[1,2]}")]
    public void Should_write_the_value_back_unchanged(string json)
    {
        // Arrange
        var original = $$"""{"value":{{json}}}""";

        // Act
        var serialized = JsonSerializer.Serialize(JsonSerializer.Deserialize<ValueHolder>(original));

        // Assert
        serialized.ShouldBe(original);
    }

    [Test]
    public void Should_write_string_created_with_from_string()
    {
        // Arrange
        var holder = new ValueHolder { Value = DiscordComponentValue.FromString("pre-filled") };

        // Act
        var serialized = JsonSerializer.Serialize(holder);

        // Assert
        serialized.ShouldBe("""{"value":"pre-filled"}""");
    }

    [Test]
    public void Should_write_default_value_as_null()
    {
        // Arrange
        var holder = new ValueHolder { Value = new DiscordComponentValue() };

        // Act
        var serialized = JsonSerializer.Serialize(holder);

        // Assert
        serialized.ShouldBe("""{"value":null}""");
    }

    [Test]
    public void Should_return_empty_string_for_default_value()
    {
        // Arrange
        var value = default(DiscordComponentValue);

        // Act & Assert
        value.ToString().ShouldBe(string.Empty);
        value.AsString().ShouldBeNull();
        value.AsBoolean().ShouldBeNull();
        value.AsInt32().ShouldBeNull();
        value.AsColor().ShouldBeNull();
    }

    [Test]
    public void Should_read_color_value()
    {
        // Act
        var value = Deserialize("""{ "value": 16711680 }""");

        // Assert
        var color = value.ShouldNotBeNull().AsColor().ShouldNotBeNull();
        color.ToArgb().ShouldBe(Color.Red.ToArgb());
        color.A.ShouldBe((byte)255);
    }

    [TestCase("\"text\"")]
    [TestCase("-1")]
    [TestCase("16777216")]
    public void Should_return_null_color_for_non_rgb_value(string json)
    {
        // Act
        var value = Deserialize($$"""{ "value": {{json}} }""");

        // Assert
        value.ShouldNotBeNull().AsColor().ShouldBeNull();
    }

    [Test]
    public void Should_write_color_created_with_from_color_as_rgb_integer()
    {
        // Arrange
        var holder = new ValueHolder { Value = DiscordComponentValue.FromColor(Color.FromArgb(128, 255, 0, 0)) };

        // Act
        var serialized = JsonSerializer.Serialize(holder);

        // Assert
        serialized.ShouldBe("""{"value":16711680}""");
    }

    [Test]
    public void Should_read_color_picker_from_modal_submit()
    {
        // Arrange
        const string json = """{ "type": 28, "id": 2, "custom_id": "color", "value": 255 }""";

        // Act
        var component = JsonSerializer.Deserialize<DiscordComponentData>(json);

        // Assert
        component.ShouldNotBeNull().Type.ShouldBe(DiscordComponentType.ColorPicker);
        component.Value.ShouldNotBeNull().AsColor().ShouldNotBeNull().ToArgb().ShouldBe(Color.Blue.ToArgb());
    }

    [Test]
    public void Should_write_color_picker_default_and_skip_it_when_unset()
    {
        // Arrange
        var options = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
        var withDefault = new DiscordComponentData { Type = DiscordComponentType.ColorPicker, CustomId = "color", Default = DiscordComponentValue.FromColor(Color.Lime) };
        var withoutDefault = withDefault with { Default = null };

        // Act
        var serializedWithDefault = JsonSerializer.Serialize(withDefault, options);
        var serializedWithoutDefault = JsonSerializer.Serialize(withoutDefault, options);

        // Assert
        serializedWithDefault.ShouldContain("\"type\":28");
        serializedWithDefault.ShouldContain("\"default\":65280");
        serializedWithoutDefault.ShouldNotContain("\"default\"");
    }

    [TestCase(true, """{"value":true}""")]
    [TestCase(false, """{"value":false}""")]
    public void Should_write_boolean_created_with_from_boolean(bool value, string expected)
    {
        // Arrange
        var holder = new ValueHolder { Value = DiscordComponentValue.FromBoolean(value) };

        // Act
        var serialized = JsonSerializer.Serialize(holder);

        // Assert
        serialized.ShouldBe(expected);
        holder.Value.ShouldNotBeNull().AsBoolean().ShouldBe(value);
    }

    [Test]
    public void Should_read_checkbox_from_modal_submit()
    {
        // Arrange
        const string json = """{ "type": 23, "id": 2, "custom_id": "terms", "value": true }""";

        // Act
        var component = JsonSerializer.Deserialize<DiscordComponentData>(json);

        // Assert
        component.ShouldNotBeNull().Type.ShouldBe(DiscordComponentType.Checkbox);
        component.Value.ShouldNotBeNull().AsBoolean().ShouldBe(true);
    }

    private static DiscordComponentValue? Deserialize(string json)
    {
        return JsonSerializer.Deserialize<ValueHolder>(json)!.Value;
    }

    private sealed class ValueHolder
    {
        [JsonPropertyName("value")]
        public DiscordComponentValue? Value { get; init; }
    }
}