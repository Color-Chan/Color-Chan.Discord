#pragma warning disable 1998
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Modals.Components;
using Modals.ModalModules;

namespace Modals.Commands;

/// <summary>
///     The command module for all the 'survey' sub commands.
/// </summary>
[SlashCommandGroup("survey", "A command group that shows the select, radio group and checkbox components.")]
public class SurveyCommand : SlashCommandModule
{
    /// <summary>
    ///     Opens the survey modal.
    /// </summary>
    /// <example>
    ///     /survey modal
    /// </example>
    [SlashCommand("modal", "Opens the survey modal.")]
    public async Task<Result<IDiscordInteractionResponse>> OpenModalAsync()
    {
        return FromSuccess(SurveyModal.Build());
    }

    /// <summary>
    ///     Sends a message with a user select.
    /// </summary>
    /// <example>
    ///     /survey reviewers
    /// </example>
    [SlashCommand("reviewers", "Sends a message with a user select.")]
    public async Task<Result<IDiscordInteractionResponse>> SendUserSelectAsync()
    {
        var actionRow = new ActionRowComponentBuilder()
            .WithSubComponent(
                new UserSelectComponentBuilder()
                    .WithCustomId(ReviewerSelectComponent.ReviewerSelectId)
                    .WithPlaceholder("Pick up to 3 reviewers")
                    .WithMaxValues(3)
            );

        var response = new InteractionResponseBuilder()
            .WithContent("Who should review this?")
            .WithComponent(actionRow.Build())
            .Build();

        return FromSuccess(response);
    }
}