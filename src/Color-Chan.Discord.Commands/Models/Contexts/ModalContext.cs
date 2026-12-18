using System.Collections.Generic;
using System.Drawing;
using Color_Chan.Discord.Core.Extensions;

namespace Color_Chan.Discord.Commands.Models.Contexts;

/// <inheritdoc cref="IModalContext" />
public class ModalContext : InteractionContext, IModalContext
{
    /// <summary>
    ///     The default constructor for the <see cref="ModalContext" /> class.
    /// </summary>
    public ModalContext()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ModalContext" /> class by copying an interaction context.
    /// </summary>
    /// <param name="context">The interaction context to copy.</param>
    public ModalContext(IInteractionContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public List<string> Args { get; set; } = new();

    /// <inheritdoc />
    public string? GetTextInputValue(string customId)
    {
        return Data.Components.FindByCustomId(customId)?.Value?.AsString();
    }

    /// <inheritdoc />
    public Color? GetColorPickerValue(string customId)
    {
        return Data.Components.FindByCustomId(customId)?.Value?.AsColor();
    }
}