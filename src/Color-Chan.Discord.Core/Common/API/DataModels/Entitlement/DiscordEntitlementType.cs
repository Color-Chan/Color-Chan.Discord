namespace Color_Chan.Discord.Core.Common.API.DataModels.Entitlement;

/// <summary>
///     The type of entitlement.
///     Docs: https://docs.discord.com/developers/resources/entitlement#entitlement-object-entitlement-types
/// </summary>
public enum DiscordEntitlementType
{
    /// <summary>
    ///     Entitlement was purchased.
    /// </summary>
    Purchase = 1,

    /// <summary>
    ///     Entitlement for a Discord Nitro subscription.
    /// </summary>
    PremiumSubscription = 2,

    /// <summary>
    ///     Entitlement was gifted by a developer.
    /// </summary>
    DeveloperGift = 3,

    /// <summary>
    ///     Entitlement was purchased by a dev in application test mode.
    /// </summary>
    TestModePurchase = 4,

    /// <summary>
    ///     Entitlement was granted when the SKU was free.
    /// </summary>
    FreePurchase = 5,

    /// <summary>
    ///     Entitlement was gifted by another user.
    /// </summary>
    UserGift = 6,

    /// <summary>
    ///     Entitlement was claimed by user for free as a Nitro Subscriber.
    /// </summary>
    PremiumPurchase = 7,
    
    /// <summary>
    ///     Entitlement was purchased as an app subscription.
    /// </summary>
    ApplicationSubscription = 8
}