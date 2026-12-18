namespace Color_Chan.Discord.Core.Common.Models;

/// <summary>
///     Represents a discord Reaction Structure API model.
///     Docs: https://docs.discord.com/developers/resources/message#reaction-object
/// </summary>
public interface IDiscordReaction
{
    /// <summary>
    ///     Times this emoji has been used to react.
    /// </summary>
    int Count { get; init; }

    /// <summary>
    ///     Whether the current user reacted using this emoji.
    /// </summary>
    bool ByMe { get; init; }

    /// <summary>
    ///     Emoji information.
    /// </summary>
    IDiscordEmoji Emoji { get; init; }
}