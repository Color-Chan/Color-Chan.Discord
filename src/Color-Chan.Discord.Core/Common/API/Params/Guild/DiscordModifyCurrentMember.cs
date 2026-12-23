using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Common.API.Params.Guild;

/// <summary>
///     Represents a discord Modify Current Member API request model.
///     Docs: https://docs.discord.com/developers/resources/guild#modify-current-member
/// </summary>
public class DiscordModifyCurrentMember
{
    /// <summary>
    ///     The nickname of the bot in the guild, set to null to remove it.
    /// </summary>
    /// <remarks>
    ///     Requires CHANGE_NICKNAME permission
    /// </remarks>
    [JsonPropertyName("nick")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Nick { get; set; }

    /// <summary>
    ///     The banner of the bot in the guild as a base64 encoded data URI, set to null to remove it.
    /// </summary>
    [JsonPropertyName("banner")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Banner { get; set; }

    /// <summary>
    ///     The avatar of the bot in the guild as a base64 encoded data URI, set to null to remove it.
    /// </summary>
    [JsonPropertyName("avatar")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Avatar { get; set; }

    /// <summary>
    ///     The bio of the bot in the guild, set to null to remove it.
    /// </summary>
    [JsonPropertyName("bio")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Bio { get; set; }
}