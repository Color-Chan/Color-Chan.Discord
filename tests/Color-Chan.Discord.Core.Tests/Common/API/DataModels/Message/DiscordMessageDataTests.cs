using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels.Message;

[TestFixture]
public class DiscordMessageDataTests : JsonTestBase<DiscordMessageData>
{
    [Test]
    public void Should_read_flags()
    {
        // Act
        var message = Deserialize("""{ "id": "1", "flags": 64 }""");

        // Assert
        message.Flags.ShouldBe(DiscordMessageFlags.Ephemeral);
    }

    [Test]
    public void Should_read_application()
    {
        // Act
        var message = Deserialize("""{ "id": "1", "application": { "id": "2", "name": "app" } }""");

        // Assert
        message.Application.ShouldNotBeNull().Id.ShouldBe(2UL);
    }

    [Test]
    public void Should_read_mentioned_channels_and_unicode_reactions()
    {
        // Arrange
        const string json = """
                            {
                              "id": "1",
                              "mention_channels": [{ "id": "2", "guild_id": "3", "type": 5, "name": "big-news" }],
                              "reactions": [{ "count": 1, "me": false, "emoji": { "id": null, "name": "🔥" } }]
                            }
                            """;

        // Act
        var message = Deserialize(json);

        // Assert
        message.MentionsChannel.ShouldNotBeNull().ShouldHaveSingleItem().Name.ShouldBe("big-news");
        message.Reactions.ShouldNotBeNull().ShouldHaveSingleItem().Emoji.Name.ShouldBe("🔥");
    }

    private DiscordMessageData Deserialize(string json)
    {
        return JsonSerializer.Deserialize<DiscordMessageData>(json, JsonOptions).ShouldNotBeNull();
    }
}