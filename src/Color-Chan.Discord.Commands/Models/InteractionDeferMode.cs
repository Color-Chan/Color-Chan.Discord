namespace Color_Chan.Discord.Commands.Models;

/// <summary>
///     How an interaction is deferred (acknowledged) before its method is executed.
/// </summary>
/// <remarks>
///     Discord requires a response within 3 seconds. Defer the interaction when the method may take longer.
/// </remarks>
public enum InteractionDeferMode
{
    /// <summary>
    ///     The interaction is not deferred. The response of the method is sent directly.
    /// </summary>
    None = 0,

    /// <summary>
    ///     The interaction is deferred with a loading state ("thinking..."), the response of the method is sent later
    ///     as a new message.
    /// </summary>
    ChannelMessage = 1,

    /// <summary>
    ///     The interaction is deferred without a loading state, the response of the method later edits the message
    ///     the component is attached to.
    /// </summary>
    /// <remarks>
    ///     Only valid for component interactions.
    /// </remarks>
    UpdateMessage = 2
}