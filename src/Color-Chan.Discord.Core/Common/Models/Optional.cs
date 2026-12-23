using System;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.Converters;

namespace Color_Chan.Discord.Core.Common.Models;

/// <summary>
///     A value that can be left out of a request. This makes it possible to tell a value that is not set, and will not be
///     sent, apart from a value that is set to null.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <remarks>
///     Add <see cref="JsonIgnoreAttribute" /> with <see cref="JsonIgnoreCondition.WhenWritingDefault" /> to the properties
///     that use this type, or null will be sent when the value is not set.
/// </remarks>
[JsonConverter(typeof(OptionalConverterFactory))]
public readonly record struct Optional<T>
{
    private readonly T _value;

    /// <summary>
    ///     Initializes a new instance of <see cref="Optional{T}" /> that is set to <paramref name="value" />.
    /// </summary>
    /// <param name="value">The value, this can be null when <typeparamref name="T" /> is nullable.</param>
    public Optional(T value)
    {
        _value = value;
        HasValue = true;
    }

    /// <summary>
    ///     Whether the value is set. This is also true when it is set to null.
    /// </summary>
    public bool HasValue { get; }

    /// <summary>
    ///     The value.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the value is not set.</exception>
    public T Value => HasValue ? _value : throw new InvalidOperationException("The value is not set.");

    /// <summary>
    ///     Converts a value to an <see cref="Optional{T}" /> that is set to <paramref name="value" />.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>
    ///     The <see cref="Optional{T}" /> that is set to <paramref name="value" />.
    /// </returns>
    public static implicit operator Optional<T>(T value)
    {
        return new Optional<T>(value);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        // The generated ToString would throw when the value is not set.
        return HasValue ? _value?.ToString() ?? "null" : "not set";
    }
}