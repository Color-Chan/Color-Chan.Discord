using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Common.Models.Message;
using Color_Chan.Discord.Rest.Models.Interaction;

namespace Color_Chan.Discord.Rest.Models.Message;

/// <inheritdoc cref="IDiscordMessageInteractionMetadata" />
public record DiscordMessageInteractionMetadata : IDiscordMessageInteractionMetadata
{
    /// <summary>
    ///     Initializes a new <see cref="DiscordMessageInteractionMetadata" />.
    /// </summary>
    /// <param name="data">The data needed to create the <see cref="DiscordMessageInteractionMetadata" />.</param>
    public DiscordMessageInteractionMetadata(DiscordMessageInteractionMetadataData data)
    {
        Id = data.Id;
        Type = data.Type;
        User = new DiscordUser(data.User);
        AuthorizingIntegrationOwners = new DiscordAuthorizingIntegrationOwners(data.AuthorizingIntegrationOwners);
        OriginalResponseMessageId = data.OriginalResponseMessageId;
        TargetUser = data.TargetUser is not null ? new DiscordUser(data.TargetUser) : null;
        TargetMessageId = data.TargetMessageId;
        InteractedMessageId = data.InteractedMessageId;
        TriggeringInteractionMetadata = data.TriggeringInteractionMetadata is not null ? new DiscordMessageInteractionMetadata(data.TriggeringInteractionMetadata) : null;
    }

    /// <inheritdoc />
    public ulong Id { get; init; }

    /// <inheritdoc />
    public DiscordInteractionRequestType Type { get; init; }

    /// <inheritdoc />
    public IDiscordUser User { get; init; }

    /// <inheritdoc />
    public IDiscordAuthorizingIntegrationOwners AuthorizingIntegrationOwners { get; init; }

    /// <inheritdoc />
    public ulong? OriginalResponseMessageId { get; init; }

    /// <inheritdoc />
    public IDiscordUser? TargetUser { get; init; }

    /// <inheritdoc />
    public ulong? TargetMessageId { get; init; }

    /// <inheritdoc />
    public ulong? InteractedMessageId { get; init; }

    /// <inheritdoc />
    public IDiscordMessageInteractionMetadata? TriggeringInteractionMetadata { get; init; }
}