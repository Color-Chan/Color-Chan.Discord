using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.DataModels;

namespace Color_Chan.Discord.Core.Common.API.Converters;

/// <summary>
///     Converts any JSON value of a component to a <see cref="DiscordComponentValue" /> and back.
/// </summary>
public class DiscordComponentValueConverter : JsonConverter<DiscordComponentValue>
{
    /// <inheritdoc />
    public override DiscordComponentValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return new DiscordComponentValue(JsonElement.ParseValue(ref reader));
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, DiscordComponentValue value, JsonSerializerOptions options)
    {
        // A default instance has no value, write it as null instead of throwing.
        if (value.Raw.ValueKind == JsonValueKind.Undefined)
        {
            writer.WriteNullValue();
            return;
        }

        value.Raw.WriteTo(writer);
    }
}
