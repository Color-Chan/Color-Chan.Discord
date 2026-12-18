using Color_Chan.Discord.Core.Common.API.DataModels.Select;
using Color_Chan.Discord.Core.Common.Models.Select;

namespace Color_Chan.Discord.Rest.Models.Select;

/// <inheritdoc cref="IDiscordSelectDefaultValue" />
public record DiscordSelectDefaultValue : IDiscordSelectDefaultValue
{
    /// <summary>
    ///     Initializes a new <see cref="DiscordSelectDefaultValue" />.
    /// </summary>
    /// <param name="data">The data needed to create the <see cref="DiscordSelectDefaultValue" />.</param>
    public DiscordSelectDefaultValue(DiscordSelectDefaultValueData data)
    {
        Id = data.Id;
        Type = data.Type;
    }

    /// <summary>
    ///     Initializes a new <see cref="DiscordSelectDefaultValue" />.
    /// </summary>
    /// <param name="id">The ID of the user, role or channel.</param>
    /// <param name="type">The type of the entity <paramref name="id" /> points to.</param>
    public DiscordSelectDefaultValue(ulong id, DiscordSelectDefaultValueType type)
    {
        Id = id;
        Type = type;
    }

    /// <inheritdoc />
    public ulong Id { get; init; }

    /// <inheritdoc />
    public DiscordSelectDefaultValueType Type { get; init; }

    /// <inheritdoc />
    public DiscordSelectDefaultValueData ToDataModel()
    {
        return new DiscordSelectDefaultValueData
        {
            Id = Id,
            Type = Type
        };
    }
}