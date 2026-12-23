using System.Collections.Generic;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Common.API.Params.Application;

/// <summary>
///     Represents a discord Create Global Application Command API request model.
///     Docs: https://docs.discord.com/developers/interactions/application-commands#create-global-application-command
/// </summary>
public record DiscordCreateApplicationCommand
{
    /// <summary>
    ///     1-32 lowercase character name matching ^[\w-]{1,32}$.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <summary>
    ///     1-100 character description.
    /// </summary>
    [JsonPropertyName("description")]
    public string Description { get; init; } = null!;

    /// <summary>
    ///     the parameters for the command.
    /// </summary>
    [JsonPropertyName("options")]
    public IEnumerable<DiscordApplicationCommandOptionData>? Options { get; init; }

    /// <summary>
    ///     The permissions a member needs to use the command, unless a guild configured something else.
    ///     Set to null to let everyone use it, or to <see cref="DiscordPermission.None" /> to only let administrators use it.
    /// </summary>
    /// <remarks>
    ///     Discord doesn't check this in DMs, set the <see cref="Contexts" /> to only allow the command in guilds.
    /// </remarks>
    [JsonPropertyName("default_member_permissions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<DiscordPermission?> DefaultMemberPermissions { get; init; }

    /// <summary>
    ///     Where the command can be used, set to null to go back to the default. Only for global commands.
    /// </summary>
    [JsonPropertyName("contexts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<IReadOnlyList<DiscordInteractionContextType>?> Contexts { get; init; }

    /// <summary>
    ///     The installation types the command is available for. Only for global commands.
    ///     Discord uses the installation types of the application when this is null.
    /// </summary>
    [JsonPropertyName("integration_types")]
    public IReadOnlyList<DiscordApplicationIntegrationType>? IntegrationTypes { get; init; }

    /// <summary>
    ///     Whether the command is age-restricted.
    /// </summary>
    [JsonPropertyName("nsfw")]
    public bool? IsNsfw { get; init; }
}