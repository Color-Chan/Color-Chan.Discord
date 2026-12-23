using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using Color_Chan.Discord.Rest.Models.Message;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Rest.Tests.Models;

[TestFixture]
public class DiscordMessageTests
{
    [Test]
    public void Should_map_flags_and_mentioned_channels()
    {
        // Arrange
        var data = new DiscordMessageData
        {
            Id = 1,
            Author = new DiscordUserData { Id = 2 },
            Flags = DiscordMessageFlags.Ephemeral,
            MentionsChannel = [new DiscordChannelMentionData { Id = 3, GuildId = 4, Type = DiscordChannelType.GuildNews, Name = "big-news" }]
        };

        // Act
        var message = new DiscordMessage(data);

        // Assert
        message.Flags.ShouldBe(DiscordMessageFlags.Ephemeral);
        var mention = message.MentionsChannel.ShouldNotBeNull().ShouldHaveSingleItem();
        mention.Id.ShouldBe(3UL);
        mention.GuildId.ShouldBe(4UL);
        mention.Type.ShouldBe(DiscordChannelType.GuildNews);
        mention.Name.ShouldBe("big-news");
    }
}