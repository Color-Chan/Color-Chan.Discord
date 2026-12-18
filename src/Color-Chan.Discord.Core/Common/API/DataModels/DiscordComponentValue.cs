using System.Text.Json;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.Converters;

namespace Color_Chan.Discord.Core.Common.API.DataModels;

/// <summary>
///     The value of a component. Depending on the component type Discord sends it as a string (text input, radio
///     group), a boolean (checkbox) or an integer (color picker).
/// </summary>
/// <remarks>
///     Use <see cref="AsString" />, <see cref="AsBoolean" /> or <see cref="AsInt32" /> to read the value as the type
///     of the component. <see cref="Raw" /> gives access to value shapes that have no typed accessor yet.
///     A default instance holds no value: its <see cref="Raw" /> is <see cref="JsonValueKind.Undefined" />, it is
///     written as JSON null and <see cref="ToString" /> returns an empty string.
/// </remarks>
[JsonConverter(typeof(DiscordComponentValueConverter))]
public readonly struct DiscordComponentValue
{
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
