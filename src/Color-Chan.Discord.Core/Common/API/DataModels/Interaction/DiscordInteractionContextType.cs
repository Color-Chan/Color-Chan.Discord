namespace Color_Chan.Discord.Core.Common.API.DataModels.Interaction;

/// <summary>
///     Represents a discord Interaction Context Type API model.
///     Docs:
///     https://docs.discord.com/developers/interactions/receiving-and-responding#interaction-object-interaction-context-types
/// </summary>
public enum DiscordInteractionContextType
{
    /// <summary>
    ///     The interaction can be used within guilds.
    /// </summary>
    Guild = 0,

    /// <summary>
    ///     The interaction can be used within DMs with the bot of the application.
    /// </summary>
    BotDm = 1,

    /// <summary>
    ///     The interaction can be used within group DMs, and DMs other than the ones with the bot of the application.
    /// </summary>
    PrivateChannel = 2
}