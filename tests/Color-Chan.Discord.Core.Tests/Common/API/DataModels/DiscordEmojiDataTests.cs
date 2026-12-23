using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels;

[TestFixture]
public class DiscordEmojiDataTests : JsonTestBase<DiscordEmojiData>
{
    [TestCase("""{ "id": null, "name": "🔥" }""")]
    [TestCase("""{ "name": "🔥" }""")]
    public void Should_read_unicode_emoji(string json)
    {
        // Act
        var emoji = JsonSerializer.Deserialize<DiscordEmojiData>(json, JsonOptions).ShouldNotBeNull();

        // Assert
        emoji.Id.ShouldBeNull();
        emoji.Name.ShouldBe("🔥");
    }

    [Test]
    public void Should_not_write_the_id_of_a_unicode_emoji()
    {
        // Arrange
        var emoji = new DiscordEmojiData { Name = "🔥" };

        // Act
        var json = JsonSerializer.SerializeToElement(emoji, JsonOptions);

        // Assert
        json.TryGetProperty("id", out _).ShouldBeFalse();
        json.GetProperty("name").GetString().ShouldBe("🔥");
    }
}