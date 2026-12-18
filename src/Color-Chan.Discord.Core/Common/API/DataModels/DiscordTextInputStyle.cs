namespace Color_Chan.Discord.Core.Common.API.DataModels;

/// <summary>
///     Represents a discord text input style API model.
///     Docs: https://discord.com/developers/docs/components/reference#text-input-text-input-styles
/// </summary>
public enum DiscordTextInputStyle
{
    /// <summary>
    ///     Single-line input.
    /// </summary>
    Short = 1,

    /// <summary>
    ///     Multi-line input.
    /// </summary>
    Paragraph = 2
}