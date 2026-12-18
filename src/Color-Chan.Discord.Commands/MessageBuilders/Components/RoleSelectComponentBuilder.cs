using System;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Select;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     The <see cref="IComponentBuilder" /> for <see cref="DiscordComponentType.RoleSelect" />s.
/// </summary>
/// <remarks>
///     A role select can be used in an <see cref="ActionRowComponentBuilder" /> in a message,
///     or wrapped in a <see cref="LabelComponentBuilder" /> in a modal.
///     In a modal the IDs of the selected roles are read with <see cref="IModalContext.GetRoleSelectValues" />
///     and the resolved roles with <c>Data.Resolved</c>.
///     In a message component interaction they are read with <c>Data.Values</c> and <c>Data.Resolved</c>
///     of the <see cref="IComponentContext" />.
/// </remarks>
public class RoleSelectComponentBuilder : BaseSelectMenuComponentBuilder<RoleSelectComponentBuilder>, IComponentBuilder
{
    /// <inheritdoc />
    /// <exception cref="ArgumentException">
    ///     Thrown when the custom ID is not set, when the minimum number of values is larger than the maximum,
    ///     when the minimum is 0 while the role select is explicitly required,
    ///     or when the number of default roles is outside the minimum and maximum number of values.
    /// </exception>
    public IDiscordComponent Build()
    {
        return BuildSelectMenu(DiscordComponentType.RoleSelect);
    }

    /// <summary>
    ///     Adds a role that is selected by default.
    /// </summary>
    /// <param name="roleId">The ID of the role.</param>
    /// <returns>
    ///     The updated <see cref="RoleSelectComponentBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when there already are 25 default values.</exception>
    /// <exception cref="ArgumentException">Thrown when the role already is a default value.</exception>
    public RoleSelectComponentBuilder AddDefaultRole(ulong roleId)
    {
        AddDefaultValue(roleId, DiscordSelectDefaultValueType.Role);
        return this;
    }
}