using System;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;

namespace Color_Chan.Discord.Commands.Extensions;

/// <summary>
///     Contains all the extension methods for <see cref="InteractionDeferMode" />.
/// </summary>
public static class InteractionDeferModeExtensions
{
    /// <summary>
    ///     Gets the deferred callback type to acknowledge an interaction with.
    /// </summary>
    /// <param name="mode">The <see cref="InteractionDeferMode" /> of the interaction.</param>
    /// <returns>
    ///     The deferred <see cref="DiscordInteractionCallbackType" />, or null when the interaction should not be deferred.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="mode" /> is not a known value.</exception>
    public static DiscordInteractionCallbackType? ToDeferCallbackType(this InteractionDeferMode mode)
    {
        return mode switch
        {
            InteractionDeferMode.None => null,
            InteractionDeferMode.ChannelMessage => DiscordInteractionCallbackType.DeferredChannelMessageWithSource,
            InteractionDeferMode.UpdateMessage => DiscordInteractionCallbackType.DeferredUpdateMessage,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown interaction defer mode.")
        };
    }
}