using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;

namespace Color_Chan.Discord.Core.Common.Models.Message;

/// <summary>
///     Represents a discord Message Interaction Metadata API model.
///     Docs:
///     https://docs.discord.com/developers/resources/message#message-interaction-metadata-object
/// </summary>
public interface IDiscordMessageInteractionMetadata
{
    /// <summary>
    ///     The id of the interaction.
    /// </summary>
    ulong Id { get; init; }

    /// <summary>
    ///     The type of the interaction.
    /// </summary>
    DiscordInteractionRequestType Type { get; init; }

    /// <summary>
    ///     The user who triggered the interaction.
    /// </summary>
    IDiscordUser User { get; init; }

    /// <summary>
    ///     Who installed the app that the interaction belongs to.
    /// </summary>
    IDiscordAuthorizingIntegrationOwners AuthorizingIntegrationOwners { get; init; }

    /// <summary>
    ///     The id of the original response message. Only set on follow-up messages.
    /// </summary>
    ulong? OriginalResponseMessageId { get; init; }

    /// <summary>
    ///     The user the command was run on. Only set for user commands.
    /// </summary>
    IDiscordUser? TargetUser { get; init; }

    /// <summary>
    ///     The id of the message the command was run on. Only set for message commands.
    /// </summary>
    ulong? TargetMessageId { get; init; }

    /// <summary>
    ///     The id of the message with the component that was used. Only set for component interactions.
    /// </summary>
    ulong? InteractedMessageId { get; init; }

    /// <summary>
    ///     The interaction that opened the modal. Only set for modal submits.
    /// </summary>
    IDiscordMessageInteractionMetadata? TriggeringInteractionMetadata { get; init; }
}