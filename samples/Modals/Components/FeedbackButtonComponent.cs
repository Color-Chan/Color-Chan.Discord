#pragma warning disable 1998
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Modals.ModalModules;

namespace Modals.Components;

/// <summary>
///     The component module for the feedback button.
/// </summary>
public class FeedbackButtonComponent : ComponentInteractionModule
{
    /// <summary>
    ///     The custom id of the feedback button.
    /// </summary>
    public const string FeedbackButtonId = "feedback_open";

    /// <summary>
    ///     Opens the feedback modal. A modal must be the first response, so this component is not deferred.
    /// </summary>
    [Component(FeedbackButtonId, DiscordComponentType.Button)]
    public async Task<Result<IDiscordInteractionResponse>> OpenFeedbackModalAsync()
    {
        return FromSuccess(FeedbackModal.Build(FeedbackModal.FeedbackButtonModalId));
    }
}