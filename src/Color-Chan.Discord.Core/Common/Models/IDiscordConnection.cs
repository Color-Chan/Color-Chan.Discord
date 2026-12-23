namespace Color_Chan.Discord.Core.Common.Models;

/// <summary>
///     Represents a discord Connection API model.
///     Docs: https://docs.discord.com/developers/resources/user#connection-object
/// </summary>
public interface IDiscordConnection
{
    /// <summary>
    ///     Id of the connection account.
    /// </summary>
    /// <remarks>
    ///     The format depends on the service, so it is not always a number.
    /// </remarks>
    string Id { get; set; }

    /// <summary>
    ///     The username of the connection account.
    /// </summary>
    string Name { get; set; }

    /// <summary>
    ///     The service of the connection (twitch, youtube).
    /// </summary>
    string Type { get; set; }

    /// <summary>
    ///     Whether the connection is revoked.
    /// </summary>
    bool? Revoked { get; set; }

    // Todo: Add partial integrations.
    // public IReadOnlyList<> integrations { get; set; }

    /// <summary>
    ///     Whether the connection is verified.
    /// </summary>
    bool Verified { get; set; }

    /// <summary>
    ///     Whether friend sync is enabled for this connection.
    /// </summary>
    bool FriendSync { get; set; }

    /// <summary>
    ///     Whether activities related to this connection will be shown in presence updates.
    /// </summary>
    bool ShowActivity { get; set; }

    /// <summary>
    ///     Visibility of this connection.
    /// </summary>
    int Visibility { get; set; }
}