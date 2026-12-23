using Color_Chan.Discord.Core.Common.API.DataModels;

namespace Color_Chan.Discord.Core.Common.Models.Message;

/// <summary>
///     Represents a discord Channel Mention Structure API model.
///     Docs: https://docs.discord.com/developers/resources/message#channel-mention-object
/// </summary>
public interface IDiscordChannelMention
{
    /// <summary>
    ///     The id of the channel.
    /// </summary>
    ulong Id { get; init; }

    /// <summary>
    ///     The id of the guild containing the channel.
    /// </summary>
    ulong GuildId { get; init; }

    /// <summary>
    ///     The type of channel.
    /// </summary>
    DiscordChannelType Type { get; init; }

    /// <summary>
    ///     The name of the channel.
    /// </summary>
    string Name { get; init; }
}