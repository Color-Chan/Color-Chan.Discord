using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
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

    [Test]
    public void Should_map_the_interaction_metadata()
    {
        // Arrange
        var data = new DiscordMessageData
        {
            Author = new DiscordUserData { Id = 2 },
            InteractionMetadata = new DiscordMessageInteractionMetadataData
            {
                Id = 3,
                Type = DiscordInteractionRequestType.ModalSubmit,
                User = new DiscordUserData { Id = 4 },
                AuthorizingIntegrationOwners = new DiscordAuthorizingIntegrationOwnersData { GuildId = 5 },
                OriginalResponseMessageId = 6,
                TriggeringInteractionMetadata = new DiscordMessageInteractionMetadataData
                {
                    Id = 7,
                    Type = DiscordInteractionRequestType.ApplicationCommand,
                    User = new DiscordUserData { Id = 4 },
                    AuthorizingIntegrationOwners = new DiscordAuthorizingIntegrationOwnersData { UserId = 8 },
                    TargetUser = new DiscordUserData { Id = 9 },
                    TargetMessageId = 10,
                    InteractedMessageId = 11
                }
            }
        };

        // Act
        var message = new DiscordMessage(data);

        // Assert
        var metadata = message.InteractionMetadata.ShouldNotBeNull();
        metadata.Id.ShouldBe(3UL);
        metadata.Type.ShouldBe(DiscordInteractionRequestType.ModalSubmit);
        metadata.User.Id.ShouldBe(4UL);
        metadata.AuthorizingIntegrationOwners.GuildId.ShouldBe(5UL);
        metadata.AuthorizingIntegrationOwners.UserId.ShouldBeNull();
        metadata.OriginalResponseMessageId.ShouldBe(6UL);
        metadata.TargetUser.ShouldBeNull();

        var triggering = metadata.TriggeringInteractionMetadata.ShouldNotBeNull();
        triggering.Id.ShouldBe(7UL);
        triggering.Type.ShouldBe(DiscordInteractionRequestType.ApplicationCommand);
        triggering.AuthorizingIntegrationOwners.UserId.ShouldBe(8UL);
        triggering.TargetUser.ShouldNotBeNull().Id.ShouldBe(9UL);
        triggering.TargetMessageId.ShouldBe(10UL);
        triggering.InteractedMessageId.ShouldBe(11UL);
        triggering.TriggeringInteractionMetadata.ShouldBeNull();
    }

    [Test]
    public void Should_not_have_interaction_metadata_for_a_normal_message()
    {
        // Arrange
        var data = new DiscordMessageData { Author = new DiscordUserData { Id = 2 } };

        // Act
        var message = new DiscordMessage(data);

        // Assert
        message.InteractionMetadata.ShouldBeNull();
    }
}