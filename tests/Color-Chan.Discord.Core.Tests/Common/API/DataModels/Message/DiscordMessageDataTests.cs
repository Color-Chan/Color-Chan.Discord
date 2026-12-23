using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels.Embed;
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

    [TestCase("12345", "12345")]
    [TestCase("-1", "-1")]
    [TestCase("18446744073709551615", "18446744073709551615")]
    [TestCase("\"abc-1\"", "abc-1")]
    [TestCase("null", null)]
    public void Should_read_nonce(string json, string? expected)
    {
        // Act
        var message = Deserialize($$"""{ "id": "1", "nonce": {{json}} }""");

        // Assert
        message.Nonce.ShouldBe(expected);
    }

    [TestCase("true")]
    [TestCase("1.5")]
    public void Should_throw_when_nonce_is_not_a_string_or_integer(string json)
    {
        // Act & Assert
        Should.Throw<JsonException>(() => Deserialize($$"""{ "id": "1", "nonce": {{json}} }"""));
    }

    [Test]
    public void Should_read_message_with_poll_result_embed()
    {
        // Act
        var message = Deserialize("""{ "id": "1", "type": 46, "embeds": [{ "type": "poll_result" }] }""");

        // Assert
        message.Embeds.ShouldHaveSingleItem().Type.ShouldBe(DiscordEmbedType.PollResult);
    }

    private DiscordMessageData Deserialize(string json)
    {
        return JsonSerializer.Deserialize<DiscordMessageData>(json, JsonOptions).ShouldNotBeNull();
    }
}