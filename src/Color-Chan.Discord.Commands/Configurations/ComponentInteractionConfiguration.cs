using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;

namespace Color_Chan.Discord.Commands.Configurations;

/// <summary>
///     This holds all the configurations for the component interactions.
/// </summary>
public class ComponentInteractionConfiguration : InteractionHandlerConfiguration
{
    /// <summary>
    ///     The <see cref="char" /> used to separate arguments in the <see cref="DiscordInteractionRequestData.CustomId" />.
    ///     Default: `;`.
    /// </summary>
    public char CustomIdDataSeparator { get; set; } = ';';
}
