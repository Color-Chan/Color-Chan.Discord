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
}