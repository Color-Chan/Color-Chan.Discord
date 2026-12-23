using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Common.API.Converters;

/// <summary>
///     Creates the <see cref="OptionalConverter{T}" /> for an <see cref="Optional{T}" />.
/// </summary>
public class OptionalConverterFactory : JsonConverterFactory
{
    /// <inheritdoc />
    public override bool CanConvert(Type typeToConvert)
    {
        return typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Optional<>);
    }

    /// <inheritdoc />
    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converterType = typeof(OptionalConverter<>).MakeGenericType(typeToConvert.GetGenericArguments());
        return (JsonConverter?)Activator.CreateInstance(converterType);
    }
}