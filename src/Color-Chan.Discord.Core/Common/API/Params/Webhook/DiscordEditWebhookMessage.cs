using System.Collections.Generic;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Embed;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Common.API.Params.Webhook;

/// <summary>
///     Represents a discord Edit Webhook Message API request model.
///     Docs: https://docs.discord.com/developers/resources/webhook#edit-webhook-message
/// </summary>
public record DiscordEditWebhookMessage
{
    /// <summary>
    ///     Contents of the message, set to null to clear it.
    /// </summary>
    [JsonPropertyName("content")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Content { get; set; }

    /// <summary>
    ///     Any embedded content, set to null to clear it.
    /// </summary>
    [JsonPropertyName("embeds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<IEnumerable<DiscordEmbedData>?> Embeds { get; set; }

    /// <summary>
    ///     Allowed mentions object.
    /// </summary>
    [JsonPropertyName("allowed_mentions")]
    public DiscordAllowedMentionsData? AllowedMentions { get; init; }

    /// <summary>
    ///     Any attached files.
    /// </summary>
    [JsonPropertyName("attachments")]
    public IEnumerable<DiscordAttachmentData>? Attachments { get; set; }

    /// <summary>
    ///     Sent if the message contains components like buttons, action rows, or other interactive components.
    /// </summary>
    [JsonPropertyName("components")]
    public IEnumerable<DiscordComponentData>? Components { get; set; }

    /// <summary>
    ///     Message flags combined as a bitfield (SUPPRESS_EMBEDS and IS_COMPONENTS_V2 only)
    /// </summary>
    [JsonPropertyName("flags")]
    public DiscordMessageFlags? Flags { get; set; }
}