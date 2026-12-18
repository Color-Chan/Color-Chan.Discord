using System.Text.Json.Serialization;

namespace Color_Chan.Discord.Core.Common.API.DataModels.Select;

/// <summary>
///     The type of the entity a select default value points to.
///     Docs: https://docs.discord.com/developers/components/reference#user-select-select-default-value-structure
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<DiscordSelectDefaultValueType>))]
public enum DiscordSelectDefaultValueType
{
    /// <summary>
    ///     The default value is a user.
    /// </summary>
    [JsonStringEnumMemberName("user")] User,

    /// <summary>
    ///     The default value is a role.
    /// </summary>
    [JsonStringEnumMemberName("role")] Role,

    /// <summary>
    ///     The default value is a channel.
    /// </summary>
    [JsonStringEnumMemberName("channel")] Channel
}