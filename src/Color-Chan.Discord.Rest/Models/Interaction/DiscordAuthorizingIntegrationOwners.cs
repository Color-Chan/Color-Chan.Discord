using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;

namespace Color_Chan.Discord.Rest.Models.Interaction;

/// <inheritdoc cref="IDiscordAuthorizingIntegrationOwners" />
public record DiscordAuthorizingIntegrationOwners : IDiscordAuthorizingIntegrationOwners
{
    /// <summary>
    ///     Initializes a new <see cref="DiscordAuthorizingIntegrationOwners" />.
    /// </summary>
    /// <param name="data">The data needed to create the <see cref="DiscordAuthorizingIntegrationOwners" />.</param>
    public DiscordAuthorizingIntegrationOwners(DiscordAuthorizingIntegrationOwnersData data)
    {
        GuildId = data.GuildId;
        UserId = data.UserId;
    }

    /// <inheritdoc />
    public ulong? GuildId { get; init; }

    /// <inheritdoc />
    public ulong? UserId { get; init; }
}