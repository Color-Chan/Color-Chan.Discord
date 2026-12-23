using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Common.API.Params.Guild;

/// <summary>
///     Represents a discord Modify Current User Nick API request model.
///     Docs: https://docs.discord.com/developers/resources/guild#modify-current-user-nick
/// </summary>
public class DiscordModifyCurrentUserNick
{
    /// <summary>
    ///     Value to set users nickname to, set to null to remove the nickname.
    /// </summary>
    /// <remarks>
    ///     Requires MANAGE_NICKNAMES permission
    /// </remarks>
    [JsonPropertyName("nick")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Nick { get; set; }
}