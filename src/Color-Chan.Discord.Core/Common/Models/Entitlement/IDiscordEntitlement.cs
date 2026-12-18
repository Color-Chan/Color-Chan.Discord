using System;
using Color_Chan.Discord.Core.Common.API.DataModels.Entitlement;

namespace Color_Chan.Discord.Core.Common.Models.Entitlement;

/// <summary>
///     Represents a Discord entitlement.
///     Docs: https://docs.discord.com/developers/resources/entitlement#entitlement-object
/// </summary>
public interface IDiscordEntitlement
{
    /// <summary>
    ///     The id of the entitlement.
    /// </summary>
    ulong Id { get; init; }

    /// <summary>
    ///     The list SKU ids to check entitlements for
    /// </summary>
    ulong SkuId { get; init; }

    /// <summary>
    ///     The Application id that owns the entitlement.
    /// </summary>
    ulong ApplicationId { get; init; }

    /// <summary>
    ///     The user id to look up entitlements for
    /// </summary>
    ulong? UserId { get; init; }

    /// <summary>
    ///     The id of the promotion that the entitlement was used with.
    /// </summary>
    ulong? PromotionId { get; init; }

    /// <summary>
    ///     The time at which the entitlement starts at.
    ///     This is only present if the entitlement is not a test subscription.
    /// </summary>
    DateTimeOffset? StartsAt { get; set; }

    /// <summary>
    ///     The time at which the entitlement ends at.
    ///     This is only present if the entitlement is not a test subscription.
    /// </summary>
    DateTimeOffset? EndsAt { get; set; }

    /// <summary>
    ///     The id of the subscription that was used to bought the entitlement.
    ///     This is only present if the entitlement was bought through a subscription.
    /// </summary>
    ulong? SubscriptionId { get; set; }

    /// <summary>
    ///     Whether the entitlement has been consumed.
    /// </summary>
    bool Consumed { get; init; }

    /// <summary>
    ///     Whether the entitlement has been deleted.
    /// </summary>
    bool Deleted { get; init; }

    /// <summary>
    ///     The type of the entitlement.
    /// </summary>
    DiscordEntitlementType Type { get; init; }
}