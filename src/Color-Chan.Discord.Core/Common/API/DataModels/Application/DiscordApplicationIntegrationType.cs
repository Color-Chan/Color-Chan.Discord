namespace Color_Chan.Discord.Core.Common.API.DataModels.Application;

/// <summary>
///     Represents a discord Application Integration Type API model.
///     Docs:
///     https://docs.discord.com/developers/resources/application#application-object-application-integration-types
/// </summary>
public enum DiscordApplicationIntegrationType
{
    /// <summary>
    ///     The application is installed to a guild.
    /// </summary>
    GuildInstall = 0,

    /// <summary>
    ///     The application is installed to a user, who can use it everywhere.
    /// </summary>
    UserInstall = 1
}