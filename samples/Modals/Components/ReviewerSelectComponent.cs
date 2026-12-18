#pragma warning disable 1998
using System.Linq;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Modals.Components;

/// <summary>
///     The component module for the reviewer user select, which shows a select in a message.
/// </summary>
public class ReviewerSelectComponent : ComponentInteractionModule
{
    /// <summary>
    ///     The custom id of the reviewer user select.
    /// </summary>
    public const string ReviewerSelectId = "reviewer_select";

    /// <summary>
    ///     Replies with the users that were picked in the user select.
    /// </summary>
    [Component(ReviewerSelectId, DiscordComponentType.UserSelect)]
    public async Task<Result<IDiscordInteractionResponse>> SelectReviewersAsync()
    {
        // In a message the picked user IDs are in Data.Values, and the users themselves in Data.Resolved.
        var userIds = Context.Data.Values ?? [];
        var mentions = userIds.Select(userId => $"<@{userId}>");

        var response = new InteractionResponseBuilder()
            .WithContent($"Reviewers: {string.Join(", ", mentions)}")
            .MakePrivate()
            .Build();

        return FromSuccess(response);
    }
}