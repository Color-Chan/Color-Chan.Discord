using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using Color_Chan.Discord.Core.Common.Models.Message;

namespace Color_Chan.Discord.Rest.Models.Message;

/// <inheritdoc cref="IDiscordChannelMention" />
public record DiscordChannelMention : IDiscordChannelMention
{
    /// <summary>
    ///     Initializes a new <see cref="DiscordChannelMention" />
    /// </summary>
    /// <param name="data">The data needed to create the <see cref="DiscordChannelMention" />.</param>
    public DiscordChannelMention(DiscordChannelMentionData data)
    {
        Id = data.Id;
        GuildId = data.GuildId;
        Type = data.Type;
        Name = data.Name;
    }

    /// <inheritdoc />
    public ulong Id { get; init; }

    /// <inheritdoc />
    public ulong GuildId { get; init; }

    /// <inheritdoc />
    public DiscordChannelType Type { get; init; }

    /// <inheritdoc />
    public string Name { get; init; }
}