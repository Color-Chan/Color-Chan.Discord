using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels;

[TestFixture]
public class DiscordAllowedMentionsDataTests : JsonTestBase<DiscordAllowedMentionsData>
{
    [TestCase(DiscordAllowedMentionsType.RoleMentions, "roles")]
    [TestCase(DiscordAllowedMentionsType.UserMentions, "users")]
    [TestCase(DiscordAllowedMentionsType.EveryoneMentions, "everyone")]
    public void Should_write_allowed_mention_type(DiscordAllowedMentionsType type, string expected)
    {
        // Arrange
        var allowedMentions = new DiscordAllowedMentionsData { Allowed = [type] };

        // Act
        var json = JsonSerializer.SerializeToElement(allowedMentions, JsonOptions);

        // Assert
        json.GetProperty("parse").EnumerateArray().ShouldHaveSingleItem().ToString().ShouldBe(expected);
    }

    [Test]
    public void Should_write_empty_parse_when_no_mentions_are_allowed()
    {
        // Act
        var json = JsonSerializer.SerializeToElement(new DiscordAllowedMentionsData(), JsonOptions);

        // Assert
        json.GetProperty("parse").GetArrayLength().ShouldBe(0);
    }
}