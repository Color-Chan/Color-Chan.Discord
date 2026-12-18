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
