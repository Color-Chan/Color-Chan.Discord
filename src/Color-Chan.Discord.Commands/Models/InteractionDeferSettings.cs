namespace Color_Chan.Discord.Commands.Models;

/// <summary>
///     How an interaction is deferred (acknowledged) before its method is executed.
/// </summary>
/// <param name="Mode">How the interaction is deferred.</param>
/// <param name="Ephemeral">
///     Whether the deferred message is only visible to the user who triggered the interaction. Only valid with
///     <see cref="InteractionDeferMode.ChannelMessage" />.
/// </param>
/// <remarks>
///     The default value does not defer the interaction.
/// </remarks>
public readonly record struct InteractionDeferSettings(InteractionDeferMode Mode, bool Ephemeral = false);
