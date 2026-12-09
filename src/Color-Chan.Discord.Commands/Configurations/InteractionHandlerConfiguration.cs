using Color_Chan.Discord.Commands.Models.Contexts;

namespace Color_Chan.Discord.Commands.Configurations;

/// <summary>
///     The configurations shared by every interaction handler.
/// </summary>
public abstract class InteractionHandlerConfiguration
{
    /// <summary>
    ///     Whether or not the handler should send a default error message when an interaction returned
    ///     unsuccessfully. Default: false.
    /// </summary>
    public bool SendDefaultErrorMessage { get; set; } = false;

    /// <summary>
    ///     Whether or not <see cref="IInteractionContext.Guild" /> should be auto loaded on interaction requests. Default: false.
    /// </summary>
    public bool EnableAutoGetGuild { get; set; } = false;

    /// <summary>
    ///     Whether or not <see cref="IInteractionContext.Channel" /> should be auto loaded on interaction requests. Default:
    ///     false.
    /// </summary>
    public bool EnableAutoGetChannel { get; set; } = false;
}
