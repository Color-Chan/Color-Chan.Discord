using System.Text.Json.Serialization;

namespace Color_Chan.Discord.Core.Common.API.DataModels;

/// <summary>
///     Represents a discord Permissions Response API model.
///     Docs: https://docs.discord.com/developers/resources/guild#get-guild-member-permissions
/// </summary>
public record DiscordPermissionsData
{
    /// <summary>
    ///     The permissions computed by discord.
    /// </summary>
    [JsonPropertyName("permissions")]
    public DiscordPermission Permissions { get; init; }
}