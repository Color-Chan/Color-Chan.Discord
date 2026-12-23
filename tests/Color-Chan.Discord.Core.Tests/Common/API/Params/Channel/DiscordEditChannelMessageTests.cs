using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.Params.Channel;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.Params.Channel;

[TestFixture]
public class DiscordEditChannelMessageTests : JsonTestBase<DiscordEditChannelMessage>
{
    [Test]
    public void Should_write_allowed_mentions_as_one_object()
    {
        // Arrange
        var message = new DiscordEditChannelMessage
        {
            AllowedMentions = new DiscordAllowedMentionsData { Allowed = [DiscordAllowedMentionsType.UserMentions] }
        };

        // Act
        var json = JsonSerializer.SerializeToElement(message, JsonOptions);

        // Assert
        var allowedMentions = json.GetProperty("allowed_mentions");
        allowedMentions.ValueKind.ShouldBe(JsonValueKind.Object);
        allowedMentions.GetProperty("parse").EnumerateArray().ShouldHaveSingleItem().ToString().ShouldBe("users");
    }

    [Test]
    public void Should_not_write_allowed_mentions_when_not_set()
    {
        // Act
        var json = JsonSerializer.SerializeToElement(new DiscordEditChannelMessage(), JsonOptions);

        // Assert
        json.TryGetProperty("allowed_mentions", out _).ShouldBeFalse();
    }
}