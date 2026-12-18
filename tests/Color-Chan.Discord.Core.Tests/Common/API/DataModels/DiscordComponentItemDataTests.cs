using System.Linq;
using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Extensions;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels;

[TestFixture]
public class DiscordComponentItemDataTests
{
    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions().RegisterJsonOptions();

    [Test]
    public void Should_read_media_gallery_items()
    {
        // Arrange
        const string json = """
                            {
                              "type": 12,
                              "items": [
                                { "media": { "url": "https://example.com/a.png" }, "description": "Alt", "spoiler": true }
                              ]
                            }
                            """;

        // Act
        var component = JsonSerializer.Deserialize<DiscordComponentData>(json, _jsonOptions);

        // Assert
        var item = component.ShouldNotBeNull().Items.ShouldNotBeNull().Single();
        item.Media.ShouldNotBeNull().Url.ShouldBe("https://example.com/a.png");
        item.Description.ShouldBe("Alt");
        item.Spoiler.ShouldBe(true);
        item.Label.ShouldBeNull();
        item.Components.ShouldBeNull();
    }

    [Test]
    public void Should_read_collapsible_items()
    {
        // Arrange
        const string json = """
                            {
                              "type": 24,
                              "items": [
                                {
                                  "label": "Rules",
                                  "description": "Read before posting",
                                  "expanded": true,
                                  "components": [ { "type": 10, "content": "Be nice" } ]
                                }
                              ]
                            }
                            """;

        // Act
        var component = JsonSerializer.Deserialize<DiscordComponentData>(json, _jsonOptions);

        // Assert
        var item = component.ShouldNotBeNull().Items.ShouldNotBeNull().Single();
        item.Label.ShouldBe("Rules");
        item.Description.ShouldBe("Read before posting");
        item.Expanded.ShouldBe(true);
        item.Media.ShouldBeNull();
        var child = item.Components.ShouldNotBeNull().Single();
        child.Type.ShouldBe(DiscordComponentType.TextDisplay);
        child.Content.ShouldBe("Be nice");
    }

    [Test]
    public void Should_only_write_the_fields_of_a_media_gallery_item()
    {
        // Arrange
        var item = new DiscordComponentItemData { Media = new DiscordUnfurledMediaItemData { Url = "https://example.com/a.png" } };

        // Act
        var serialized = JsonSerializer.Serialize(item, _jsonOptions);

        // Assert
        serialized.ShouldBe("""{"media":{"url":"https://example.com/a.png"}}""");
    }

    [Test]
    public void Should_only_write_the_fields_of_a_collapsible_item()
    {
        // Arrange
        var item = new DiscordComponentItemData
        {
            Label = "Rules",
            Components = [new DiscordComponentData { Type = DiscordComponentType.TextDisplay, Content = "Be nice" }]
        };

        // Act
        var serialized = JsonSerializer.Serialize(item, _jsonOptions);

        // Assert
        serialized.ShouldBe("""{"label":"Rules","components":[{"type":10,"content":"Be nice"}]}""");
    }

    [Test]
    public void Should_read_overflow_menu_groups()
    {
        // Arrange
        const string json = """
                            {
                              "type": 25,
                              "groups": [
                                {
                                  "label": "Moderation",
                                  "components": [
                                    { "type": 26, "custom_id": "kick", "label": "Kick", "style": 1 },
                                    { "type": 26, "custom_id": "ban", "label": "Ban", "style": 2 }
                                  ]
                                },
                                {
                                  "components": [
                                    { "type": 26, "label": "View History", "style": 3, "url": "https://example.com" }
                                  ]
                                }
                              ]
                            }
                            """;

        // Act
        var component = JsonSerializer.Deserialize<DiscordComponentData>(json, _jsonOptions);

        // Assert
        var groups = component.ShouldNotBeNull().Groups.ShouldNotBeNull().ToList();
        groups.Count.ShouldBe(2);
        groups[0].Label.ShouldBe("Moderation");
        var items = groups[0].Components.ShouldNotBeNull().ToList();
        items[0].CustomId.ShouldBe("kick");
        items[1].MenuActionItemStyle.ShouldBe(DiscordMenuActionItemStyle.Danger);
        groups[1].Label.ShouldBeNull();
        groups[1].Components.ShouldNotBeNull().Single().Url.ShouldBe("https://example.com");
    }
}