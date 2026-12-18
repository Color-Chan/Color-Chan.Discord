using System;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;

namespace Color_Chan.Discord.Commands.Extensions;

/// <summary>
///     Contains all the extension methods for <see cref="InteractionDeferSettings" />.
/// </summary>
public static class InteractionDeferSettingsExtensions
{
    /// <summary>
    ///     Gets the deferred response to acknowledge an interaction with.
    /// </summary>
    /// <param name="settings">The <see cref="InteractionDeferSettings" /> of the interaction.</param>
    /// <returns>
    ///     The deferred <see cref="DiscordInteractionResponseData" />, or null when the interaction should not be deferred.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the mode is not a known value.</exception>
    public static DiscordInteractionResponseData? ToDeferResponse(this InteractionDeferSettings settings)
    {
        var callbackType = settings.Mode switch
        {
            InteractionDeferMode.None => (DiscordInteractionCallbackType?)null,
            InteractionDeferMode.ChannelMessage => DiscordInteractionCallbackType.DeferredChannelMessageWithSource,
            InteractionDeferMode.UpdateMessage => DiscordInteractionCallbackType.DeferredUpdateMessage,
            _ => throw new ArgumentOutOfRangeException(nameof(settings), settings.Mode, "Unknown interaction defer mode.")
        };

        if (callbackType is null)
        {
            return null;
        }

        return new DiscordInteractionResponseData
        {
            Type = callbackType.Value,
            Data = settings.Ephemeral ? new DiscordInteractionCallbackData { Flags = DiscordMessageFlags.Ephemeral } : null
        };
    }
}