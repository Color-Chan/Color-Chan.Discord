using System.Drawing;
using System.Text.Json;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.Converters;

namespace Color_Chan.Discord.Core.Common.API.DataModels;

/// <summary>
///     The value of a component. Depending on the component type Discord sends it as a string (text input, radio
///     group), a boolean (checkbox) or an integer (color picker).
/// </summary>
/// <remarks>
///     Use <see cref="AsString" />, <see cref="AsBoolean" />, <see cref="AsInt32" /> or <see cref="AsColor" /> to read
///     the value as the type of the component. <see cref="Raw" /> gives access to value shapes that have no typed
///     accessor yet.
///     A default instance holds no value: its <see cref="Raw" /> is <see cref="JsonValueKind.Undefined" />, it is
///     written as JSON null and <see cref="ToString" /> returns an empty string.
/// </remarks>
[JsonConverter(typeof(DiscordComponentValueConverter))]
public readonly struct DiscordComponentValue
{
    private const int MaxRgbValue = 0xFFFFFF;
    private const int OpaqueAlpha = unchecked((int)0xFF000000);

    /// <summary>
    ///     Initializes a new instance of <see cref="DiscordComponentValue" />.
    /// </summary>
    /// <param name="raw">The raw JSON value. It is cloned, so it stays valid after its document is disposed.</param>
    public DiscordComponentValue(JsonElement raw)
    {
        Raw = raw.Clone();
    }

    /// <summary>
    ///     The raw JSON value.
    /// </summary>
    public JsonElement Raw { get; }

    /// <summary>
    ///     Creates a string value, for example to pre-fill a text input.
    /// </summary>
    /// <param name="value">The string value.</param>
    /// <returns>The <see cref="DiscordComponentValue" /> holding the string.</returns>
    public static DiscordComponentValue FromString(string value)
    {
        return new DiscordComponentValue(JsonSerializer.SerializeToElement(value));
    }

    /// <summary>
    ///     Creates an RGB integer value, for example to pre-select a color in a color picker.
    /// </summary>
    /// <param name="color">The color. Its alpha channel is ignored, Discord does not support transparency.</param>
    /// <returns>The <see cref="DiscordComponentValue" /> holding the RGB integer.</returns>
    public static DiscordComponentValue FromColor(Color color)
    {
        return new DiscordComponentValue(JsonSerializer.SerializeToElement(color.ToArgb() & MaxRgbValue));
    }

    /// <summary>
    ///     Creates a boolean value, for example to check a checkbox by default.
    /// </summary>
    /// <param name="value">The boolean value.</param>
    /// <returns>
    ///     The <see cref="DiscordComponentValue" /> holding the boolean.
    /// </returns>
    public static DiscordComponentValue FromBoolean(bool value)
    {
        return new DiscordComponentValue(JsonSerializer.SerializeToElement(value));
    }

    /// <summary>
    ///     Reads the value as a string, as sent by text inputs and radio groups.
    /// </summary>
    /// <returns>The string, or null when the value is not a string.</returns>
    public string? AsString()
    {
        return Raw.ValueKind == JsonValueKind.String ? Raw.GetString() : null;
    }

    /// <summary>
    ///     Reads the value as a boolean, as sent by checkboxes.
    /// </summary>
    /// <returns>The boolean, or null when the value is not a boolean.</returns>
    public bool? AsBoolean()
    {
        return Raw.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => null
        };
    }

    /// <summary>
    ///     Reads the value as an integer, as sent by color pickers.
    /// </summary>
    /// <returns>The integer, or null when the value is not a number that fits in an <see cref="int" />.</returns>
    public int? AsInt32()
    {
        return Raw.ValueKind == JsonValueKind.Number && Raw.TryGetInt32(out var value) ? value : null;
    }

    /// <summary>
    ///     Reads the value as an opaque color, as sent by color pickers.
    /// </summary>
    /// <returns>The color, or null when the value is not an RGB integer between 0 and 16777215.</returns>
    public Color? AsColor()
    {
        var rgb = AsInt32();
        if (rgb is null or < 0 or > MaxRgbValue)
        {
            return null;
        }

        return Color.FromArgb(OpaqueAlpha | rgb.Value);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Raw.ValueKind switch
        {
            JsonValueKind.Undefined => string.Empty,
            JsonValueKind.String => Raw.GetString() ?? string.Empty,
            _ => Raw.GetRawText()
        };
    }
}