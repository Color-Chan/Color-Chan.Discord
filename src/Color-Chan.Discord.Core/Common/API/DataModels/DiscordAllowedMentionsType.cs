using System.Text.Json.Serialization;

namespace Color_Chan.Discord.Core.Common.API.DataModels;

/// <summary>
///     Represents a discord Allowed Mention Types API model.
///     Docs: https://docs.discord.com/developers/resources/message#allowed-mentions-object-allowed-mention-types
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<DiscordAllowedMentionsType>))]
public enum DiscordAllowedMentionsType
{
    /// <summary>
    ///     Controls role mentions.
    /// </summary>
    [JsonStringEnumMemberName("roles")] RoleMentions,

    /// <summary>
    ///     Controls user mentions.
    /// </summary>
    [JsonStringEnumMemberName("users")] UserMentions,

    /// <summary>
    ///     Controls @everyone and @here mentions
    /// </summary>
    [JsonStringEnumMemberName("everyone")] EveryoneMentions
}