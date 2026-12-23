namespace Color_Chan.Discord.Core.Common.API.DataModels.Embed;

/// <summary>
///     The specific type for a <see cref="DiscordEmbedData" />.
/// </summary>
public enum DiscordEmbedType
{
    /// <summary>
    ///     Generic embed rendered from embed attributes
    /// </summary>
    Rich,

    /// <summary>
    ///     An image embed.
    /// </summary>
    Image,

    /// <summary>
    ///     An video embed.
    /// </summary>
    Video,

    /// <summary>
    ///     A gif image embed rendered as a video embed.
    /// </summary>
    Gif,

    /// <summary>
    ///     An article embed.
    /// </summary>
    Article,

    /// <summary>
    ///     A link embed.
    /// </summary>
    Link,

    /// <summary>
    ///     An audio embed.
    /// </summary>
    Audio,

    /// <summary>
    ///     The result of a poll.
    /// </summary>
    PollResult,

    /// <summary>
    ///     A link preview built from discord components.
    /// </summary>
    Components,

    /// <summary>
    ///     An embed type that is not known by the library.
    /// </summary>
    Unknown
}