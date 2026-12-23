using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Rest.Models;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders;

[TestFixture]
public class InteractionResponseBuilderTests
{
    [Test]
    public void Should_build_response_with_allowed_mentions()
    {
        // Arrange
        var data = new DiscordAllowedMentionsData
        {
            Allowed = [DiscordAllowedMentionsType.EveryoneMentions],
            AllowedRoles = [1UL],
            AllowedUsers = [2UL],
            ShouldReplyMentionsAuthor = true
        };

        // Act
        var response = new InteractionResponseBuilder()
            .WithAllowedMentions(new DiscordAllowedMentions(data))
            .Build();

        // Assert
        var allowedMentions = response.Data.ShouldNotBeNull().ToDataModel().AllowedMentions.ShouldNotBeNull();
        allowedMentions.Allowed.ShouldBe([DiscordAllowedMentionsType.EveryoneMentions]);
        allowedMentions.AllowedRoles.ShouldBe([1UL]);
        allowedMentions.AllowedUsers.ShouldBe([2UL]);
        allowedMentions.ShouldReplyMentionsAuthor.ShouldBeTrue();
    }
}