using System.Linq;
using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Select;
using Color_Chan.Discord.Core.Extensions;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels.Select;

[TestFixture]
public class DiscordSelectDefaultValueDataTests
{
    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions().RegisterJsonOptions();

    [TestCase(DiscordSelectDefaultValueType.User, "user")]
    [TestCase(DiscordSelectDefaultValueType.Role, "role")]
    [TestCase(DiscordSelectDefaultValueType.Channel, "channel")]
    public void Should_write_type_as_lowercase_string(DiscordSelectDefaultValueType type, string expected)
    {
        // Arrange
        var defaultValue = new DiscordSelectDefaultValueData { Id = 123, Type = type };

        // Act
        var serialized = JsonSerializer.Serialize(defaultValue, _jsonOptions);

        // Assert
        serialized.ShouldBe($$"""{"id":"123","type":"{{expected}}"}""");
    }

    [Test]
    public void Should_read_default_values_of_a_role_select()
    {
        // Arrange
        const string json = """
                            {
                              "type": 6,
                              "custom_id": "roles",
                              "default_values": [
                                { "id": "123", "type": "role" },
                                { "id": "456", "type": "role" }
                              ]
                            }
                            """;

        // Act
        var component = JsonSerializer.Deserialize<DiscordComponentData>(json, _jsonOptions);

        // Assert
        var defaultValues = component.ShouldNotBeNull().DefaultValues.ShouldNotBeNull().ToList();
        defaultValues.Count.ShouldBe(2);
        defaultValues[0].ShouldBe(new DiscordSelectDefaultValueData { Id = 123, Type = DiscordSelectDefaultValueType.Role });
        defaultValues[1].Id.ShouldBe(456UL);
    }

    [Test]
    public void Should_skip_default_values_when_unset()
    {
        // Arrange
        var component = new DiscordComponentData { Type = DiscordComponentType.UserSelect, CustomId = "users" };

        // Act
        var serialized = JsonSerializer.Serialize(component, _jsonOptions);

        // Assert
        serialized.ShouldNotContain("default_values");
    }
}