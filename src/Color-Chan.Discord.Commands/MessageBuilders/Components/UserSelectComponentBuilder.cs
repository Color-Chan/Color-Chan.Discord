using System;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Select;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.UserSelect" />s.
/// </summary>
/// <remarks>
///     A user select can be used in an <see cref="ActionRowComponentBuilder" /> in a message,
///     or wrapped in a <see cref="LabelComponentBuilder" /> in a modal.
///     In a modal the IDs of the selected users are read with <see cref="IModalContext.GetUserSelectValues" />
///     and the resolved users and members with <c>Data.Resolved</c>.
///     In a message component interaction they are read with <c>Data.Values</c> and <c>Data.Resolved</c>
///     of the <see cref="IComponentContext" />.
/// </remarks>
public class UserSelectComponentBuilder : BaseSelectMenuComponentBuilder<UserSelectComponentBuilder>, IComponentBuilder
{
    /// <inheritdoc />
    /// <exception cref="ArgumentException">
    ///     Thrown when the custom ID is not set, when the minimum number of values is larger than the maximum,
    ///     when the minimum is 0 while the user select is explicitly required,
    ///     or when the number of default users is outside the minimum and maximum number of values.
    /// </exception>
    public IDiscordComponent Build()
    {
        return BuildSelectMenu(DiscordComponentType.UserSelect);
    }

    /// <summary>
    ///     Adds a user that is selected by default.
    /// </summary>
    /// <param name="userId">The ID of the user.</param>
    /// <returns>
    ///     The updated <see cref="UserSelectComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when there already are 25 default values.</exception>
    /// <exception cref="ArgumentException">Thrown when the user already is a default value.</exception>
    public UserSelectComponentBuilder AddDefaultUser(ulong userId)
    {
        AddDefaultValue(userId, DiscordSelectDefaultValueType.User);
        return this;
    }
}