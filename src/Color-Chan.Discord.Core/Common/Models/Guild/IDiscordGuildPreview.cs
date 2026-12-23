using System.Collections.Generic;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;

namespace Color_Chan.Discord.Core.Common.Models.Guild;

/// <summary>
///     Represents a discord Guild Preview Structure API model.
///     Docs: https://docs.discord.com/developers/resources/guild#guild-preview-object-guild-preview-structure
/// </summary>
public interface IDiscordGuildPreview
{
    /// <summary>
    ///     Guild id.
    /// </summary>
    ulong Id { get; init; }

    /// <summary>
    ///     Guild name (2-100 characters, excluding trailing and leading whitespace).
    /// </summary>
    string Name { get; init; }

    /// <summary>
    ///     Icon hash.
    /// </summary>
    string? Icon { get; init; }

    /// <summary>
    ///     Splash hash.
    /// </summary>
    string? Splash { get; init; }

    /// <summary>
    ///     Discovery splash hash; only present for guilds with the "DISCOVERABLE" feature.
    /// </summary>
    string? DiscoverySplash { get; init; }

    /// <summary>
    ///     Custom guild emojis.
    /// </summary>
    IEnumerable<IDiscordEmoji> Emojis { get; set; }

    /// <summary>
    ///     Enabled guild features.
    /// </summary>
    IEnumerable<DiscordGuildFeature> Features { get; set; }

    /// <summary>
    ///     Approximate number of members in this guild.
    /// </summary>
    int? ApproximateMemberCount { get; set; }

    /// <summary>
    ///     Approximate number of online members in this guild.
    /// </summary>
    int? ApproximatePresenceCount { get; set; }

    /// <summary>
    ///     The description for the guild, if the guild is discoverable.
    /// </summary>
    string? Description { get; init; }
}