using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Color_Chan.Discord.Core.Common.API.Converters;

/// <summary>
///     Converts a nonce to a <see cref="string" />. Discord sends it back as a <see cref="string" /> or an integer.
/// </summary>
public class DiscordNonceConverter : JsonConverter<string>
{
    /// <inheritdoc />
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number when reader.TryGetInt64(out var number) => number.ToString(CultureInfo.InvariantCulture),
            JsonTokenType.Number when reader.TryGetUInt64(out var number) => number.ToString(CultureInfo.InvariantCulture),
            _ => throw new JsonException("Failed to convert nonce, expected a string or an integer.")
        };
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}