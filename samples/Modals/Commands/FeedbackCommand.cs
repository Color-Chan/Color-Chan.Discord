#pragma warning disable 1998
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Modals.Components;
using Modals.ModalModules;

namespace Modals.Commands;

/// <summary>
///     The command module for all the 'feedback' sub commands.
/// </summary>
[SlashCommandGroup("feedback", "A command group that contains all the 'feedback' sub commands.")]
public class FeedbackCommand : SlashCommandModule
{
    /// <summary>
    ///     Opens the feedback modal directly.
    /// </summary>
    /// <example>
    ///     /feedback modal
    /// </example>
    [SlashCommand("modal", "Opens the feedback modal.")]
    public async Task<Result<IDiscordInteractionResponse>> OpenModalAsync()
    {
        return FromSuccess(FeedbackModal.Build(FeedbackModal.FeedbackModalId));
    }

    /// <summary>
    ///     Sends a message with a button that opens the feedback modal.
    /// </summary>
    /// <example>
    ///     /feedback button
    /// </example>
    [SlashCommand("button", "Sends a button that opens the feedback modal.")]
    public async Task<Result<IDiscordInteractionResponse>> SendButtonAsync()
    {
        var actionRow = new ActionRowComponentBuilder()
            .WithSubComponent(
                new ButtonComponentBuilder()
                    .WithLabel("Give feedback")
                    .WithStyle(DiscordButtonStyle.Primary)
                    .WithCustomId(FeedbackButtonComponent.FeedbackButtonId)
            );

        var response = new InteractionResponseBuilder()
            .WithContent("Click the button to give feedback.")
            .WithComponent(actionRow.Build())
            .Build();

        return FromSuccess(response);
    }
}