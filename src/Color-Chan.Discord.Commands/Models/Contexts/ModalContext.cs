using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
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

    /// <inheritdoc />
    public IReadOnlyList<string>? GetStringSelectValues(string customId)
    {
        return GetValues(customId);
    }

    /// <inheritdoc />
    public IReadOnlyList<ulong>? GetUserSelectValues(string customId)
    {
        return GetSnowflakeValues(customId);
    }

    /// <inheritdoc />
    public IReadOnlyList<ulong>? GetRoleSelectValues(string customId)
    {
        return GetSnowflakeValues(customId);
    }

    /// <inheritdoc />
    public string? GetRadioGroupValue(string customId)
    {
        return Data.Components.FindByCustomId(customId)?.Value?.AsString();
    }

    /// <inheritdoc />
    public IReadOnlyList<string>? GetCheckboxGroupValues(string customId)
    {
        return GetValues(customId);
    }

    /// <inheritdoc />
    public bool? GetCheckboxValue(string customId)
    {
        return Data.Components.FindByCustomId(customId)?.Value?.AsBoolean();
    }

    private IReadOnlyList<string>? GetValues(string customId)
    {
        var component = Data.Components.FindByCustomId(customId);
        if (component is null)
        {
            return null;
        }

        return component.Values ?? [];
    }

    private IReadOnlyList<ulong>? GetSnowflakeValues(string customId)
    {
        var values = GetValues(customId);
        if (values is null)
        {
            return null;
        }

        var ids = new List<ulong>(values.Count);
        foreach (var value in values)
        {
            if (ulong.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var id))
            {
                ids.Add(id);
            }
        }

        return ids;
    }
}