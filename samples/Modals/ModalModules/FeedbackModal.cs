#pragma warning disable 1998
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Modals.ModalModules;

/// <summary>
///     The modal module that handles the submitted feedback modals.
/// </summary>
public class FeedbackModal : ModalInteractionModule
{
    /// <summary>
    ///     The custom id of the modal opened by the slash command.
    /// </summary>
    public const string FeedbackModalId = "feedback";

    /// <summary>
    ///     The custom id of the modal opened by the button.
    /// </summary>
    public const string FeedbackButtonModalId = "feedback_button";

    private const string FeedbackTextId = "feedback_text";

    /// <summary>
    ///     Builds the feedback modal.
    /// </summary>
    /// <param name="customId">The custom id of the modal, it decides which method handles the submitted modal.</param>
    /// <returns>The response that opens the modal.</returns>
    public static IDiscordInteractionResponse Build(string customId)
    {
        var textInput = new TextInputComponentBuilder()
            .WithCustomId(FeedbackTextId)
            .WithStyle(DiscordTextInputStyle.Paragraph)
            .WithPlaceholder("Tell us what you think...")
            .WithMaxLength(1000)
            .Build();

        return new ModalBuilder()
            .WithCustomId(customId)
            .WithTitle("Feedback")
            .WithComponent(new TextDisplayComponentBuilder().WithContent("Thanks for taking the time to give feedback!").Build())
            .WithComponent(new LabelComponentBuilder().WithLabel("Your feedback").WithComponent(textInput).Build())
            .Build();
    }

    /// <summary>
    ///     Handles the modal opened by the slash command, by replying with the submitted feedback.
    /// </summary>
    [Modal(FeedbackModalId)]
    public async Task<Result<IDiscordInteractionResponse>> FeedbackAsync()
    {
        var feedback = Context.GetTextInputValue(FeedbackTextId);

        var response = new InteractionResponseBuilder()
            .WithContent($"Thanks for your feedback: {feedback}")
            .MakePrivate()
            .Build();

        return FromSuccess(response);
    }

    /// <summary>
    ///     Handles the modal opened by the button, by editing the message that has the button.
    /// </summary>
    [Modal(FeedbackButtonModalId, Defer = InteractionDeferMode.UpdateMessage)]
    public async Task<Result<IDiscordInteractionResponse>> FeedbackFromButtonAsync()
    {
        var feedback = Context.GetTextInputValue(FeedbackTextId);

        var response = new InteractionResponseBuilder()
            .WithContent($"Feedback received: {feedback}")
            .EmptyComponents()
            .Build(DiscordInteractionCallbackType.UpdateMessage);

        return FromSuccess(response);
    }
}