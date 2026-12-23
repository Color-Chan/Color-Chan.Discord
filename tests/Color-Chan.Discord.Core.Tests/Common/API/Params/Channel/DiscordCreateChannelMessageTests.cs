using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.Params.Channel;
using Color_Chan.Discord.Core.Extensions;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.Params.Channel;

[TestFixture]
public class DiscordCreateChannelMessageTests
{
    private readonly JsonSerializerOptions _options = new JsonSerializerOptions().RegisterJsonOptions();

    [Test]
    public void Should_write_allowed_mentions_as_one_object()
    {
        // Arrange
        var message = new DiscordCreateChannelMessage
        {
            AllowedMentions = new DiscordAllowedMentionsData { Allowed = [DiscordAllowedMentionsType.UserMentions] }
        };

        // Act
        var json = JsonSerializer.SerializeToElement(message, _options);

        // Assert
        json.GetProperty("allowed_mentions").GetRawText().ShouldBe("""{"parse":["users"],"roles":[],"users":[],"replied_user":false}""");
    }

    [Test]
    public void Should_not_write_allowed_mentions_when_not_set()
    {
        // Act
        var json = JsonSerializer.SerializeToElement(new DiscordCreateChannelMessage(), _options);

        // Assert
        json.TryGetProperty("allowed_mentions", out _).ShouldBeFalse();
    }
}