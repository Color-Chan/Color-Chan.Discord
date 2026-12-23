namespace Color_Chan.Discord.Core.Common.Models.Interaction;

/// <summary>
///     Represents a discord Authorizing Integration Owners API model: who installed the app that an interaction belongs to.
///     Docs:
///     https://docs.discord.com/developers/interactions/receiving-and-responding#interaction-object-authorizing-integration-owners-object
/// </summary>
public interface IDiscordAuthorizingIntegrationOwners
{
    /// <summary>
    ///     The id of the guild the app is installed in, or 0 when the interaction comes from a DM with the bot.
    ///     Null when the interaction doesn't use a guild install.
    /// </summary>
    ulong? GuildId { get; init; }

    /// <summary>
    ///     The id of the user that installed the app. Null when the interaction doesn't use a user install.
    /// </summary>
    ulong? UserId { get; init; }
}