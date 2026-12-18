using Color_Chan.Discord.Core.Common.API.DataModels.Select;

namespace Color_Chan.Discord.Core.Common.Models.Select;

/// <summary>
///     Represents a discord Select Default Value Structure API model. It pre-selects a user, role or channel in a
///     user, role, mentionable or channel select.
///     Docs: https://docs.discord.com/developers/components/reference#user-select-select-default-value-structure
/// </summary>
public interface IDiscordSelectDefaultValue
{
    /// <summary>
    ///     The ID of the user, role or channel.
    /// </summary>
    ulong Id { get; init; }

    /// <summary>
    ///     The type of the entity <see cref="Id" /> points to.
    /// </summary>
    DiscordSelectDefaultValueType Type { get; init; }

    /// <summary>
    ///     Converts the model back to a discord data model so that it can be send to discord.
    /// </summary>
    /// <returns>
    ///     The converted <see cref="DiscordSelectDefaultValueData" />.
    /// </returns>
    DiscordSelectDefaultValueData ToDataModel();
}