using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Message;

namespace Color_Chan.Discord.Core.Common.API.DataModels.Message;

/// <inheritdoc cref="IDiscordMessageInteractionMetadata" />
public record DiscordMessageInteractionMetadataData
{
    /// <inheritdoc cref="IDiscordMessageInteractionMetadata.Id" />
    [JsonPropertyName("id")]
    public ulong Id { get; init; }

    /// <inheritdoc cref="IDiscordMessageInteractionMetadata.Type" />
    [JsonPropertyName("type")]
    public DiscordInteractionRequestType Type { get; init; }

    /// <inheritdoc cref="IDiscordMessageInteractionMetadata.User" />
    [JsonPropertyName("user")]
    public DiscordUserData User { get; init; } = null!;

    /// <inheritdoc cref="IDiscordMessageInteractionMetadata.AuthorizingIntegrationOwners" />
    [JsonPropertyName("authorizing_integration_owners")]
    public DiscordAuthorizingIntegrationOwnersData AuthorizingIntegrationOwners { get; init; } = null!;

    /// <inheritdoc cref="IDiscordMessageInteractionMetadata.OriginalResponseMessageId" />
    [JsonPropertyName("original_response_message_id")]
    public ulong? OriginalResponseMessageId { get; init; }

    /// <inheritdoc cref="IDiscordMessageInteractionMetadata.TargetUser" />
    [JsonPropertyName("target_user")]
    public DiscordUserData? TargetUser { get; init; }

    /// <inheritdoc cref="IDiscordMessageInteractionMetadata.TargetMessageId" />
    [JsonPropertyName("target_message_id")]
    public ulong? TargetMessageId { get; init; }

    /// <inheritdoc cref="IDiscordMessageInteractionMetadata.InteractedMessageId" />
    [JsonPropertyName("interacted_message_id")]
    public ulong? InteractedMessageId { get; init; }

    /// <inheritdoc cref="IDiscordMessageInteractionMetadata.TriggeringInteractionMetadata" />
    [JsonPropertyName("triggering_interaction_metadata")]
    public DiscordMessageInteractionMetadataData? TriggeringInteractionMetadata { get; init; }
}