using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;

namespace Color_Chan.Discord.Commands.Configurations;

/// <summary>
///     This holds all the configurations for the modal submit interactions.
/// </summary>
public class ModalInteractionConfiguration : InteractionHandlerConfiguration
{
    /// <summary>
    ///     The <see cref="char" /> used to separate arguments in the <see cref="DiscordInteractionRequestData.CustomId" />
    ///     of a modal. Default: `;`.
    /// </summary>
    public char CustomIdDataSeparator { get; set; } = ';';
}