using System.Collections.Generic;
using System.Drawing;
using Color_Chan.Discord.Commands.Models.Info;

namespace Color_Chan.Discord.Commands.Models.Contexts;

/// <summary>
///     The context for all modal submit interactions.
/// </summary>
/// <remarks>
///     The submitted components are available in <see cref="IInteractionContext.Data" />.
/// </remarks>
public interface IModalContext : IInteractionContext
{
    /// <summary>
    ///     The arguments embedded in the <see cref="IModalInfo.CustomId" />.
    /// </summary>
    List<string> Args { get; set; }

    /// <summary>
    ///     Gets the value the user entered in a text input of the submitted modal.
    /// </summary>
    /// <param name="customId">The custom id of the text input.</param>
    /// <returns>
    ///     The entered text, an empty string when an optional text input was left empty, or null when the modal has no
    ///     component with the given <paramref name="customId" />.
    /// </returns>
    string? GetTextInputValue(string customId);

    /// <summary>
    ///     Gets the color the user picked in a color picker of the submitted modal.
    /// </summary>
    /// <param name="customId">The custom id of the color picker.</param>
    /// <returns>
    ///     The picked color, or null when an optional color picker was left empty or the modal has no component with the
    ///     given <paramref name="customId" />.
    /// </returns>
    Color? GetColorPickerValue(string customId);

    /// <summary>
    ///     Gets the option values the user selected in a string select of the submitted modal.
    /// </summary>
    /// <param name="customId">The custom id of the string select.</param>
    /// <returns>
    ///     The values of the selected options, an empty list when an optional string select was left empty, or null when
    ///     the modal has no component with the given <paramref name="customId" />.
    /// </returns>
    IReadOnlyList<string>? GetStringSelectValues(string customId);

    /// <summary>
    ///     Gets the IDs of the users the user selected in a user select of the submitted modal.
    /// </summary>
    /// <remarks>
    ///     The selected users and members are available in <see cref="IInteractionContext.Data" />'s resolved data.
    /// </remarks>
    /// <param name="customId">The custom id of the user select.</param>
    /// <returns>
    ///     The IDs of the selected users, an empty list when an optional user select was left empty, or null when the
    ///     modal has no component with the given <paramref name="customId" />.
    /// </returns>
    IReadOnlyList<ulong>? GetUserSelectValues(string customId);

    /// <summary>
    ///     Gets the IDs of the roles the user selected in a role select of the submitted modal.
    /// </summary>
    /// <remarks>
    ///     The selected roles are available in <see cref="IInteractionContext.Data" />'s resolved data.
    /// </remarks>
    /// <param name="customId">The custom id of the role select.</param>
    /// <returns>
    ///     The IDs of the selected roles, an empty list when an optional role select was left empty, or null when the
    ///     modal has no component with the given <paramref name="customId" />.
    /// </returns>
    IReadOnlyList<ulong>? GetRoleSelectValues(string customId);

    /// <summary>
    ///     Gets the value of the option the user picked in a radio group of the submitted modal.
    /// </summary>
    /// <param name="customId">The custom id of the radio group.</param>
    /// <returns>
    ///     The value of the picked option, or null when an optional radio group was left empty or the modal has no
    ///     component with the given <paramref name="customId" />.
    /// </returns>
    string? GetRadioGroupValue(string customId);

    /// <summary>
    ///     Gets the values of the options the user checked in a checkbox group of the submitted modal.
    /// </summary>
    /// <param name="customId">The custom id of the checkbox group.</param>
    /// <returns>
    ///     The values of the checked options, an empty list when no option was checked, or null when the modal has no
    ///     component with the given <paramref name="customId" />.
    /// </returns>
    IReadOnlyList<string>? GetCheckboxGroupValues(string customId);

    /// <summary>
    ///     Gets whether the user checked a checkbox of the submitted modal.
    /// </summary>
    /// <param name="customId">The custom id of the checkbox.</param>
    /// <returns>
    ///     Whether the checkbox is checked, or null when the modal has no component with the given
    ///     <paramref name="customId" />.
    /// </returns>
    bool? GetCheckboxValue(string customId);
}