using System;
using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Core.Common.Models.Select;

namespace Color_Chan.Discord.Commands.MessageBuilders.Components;

/// <summary>
///     Shared validation for the options of radio groups and checkbox groups.
/// </summary>
internal static class GroupOptionValidator
{
    /// <summary>
    ///     Validates a single radio group or checkbox group option.
    /// </summary>
    /// <param name="option">The option to validate.</param>
    /// <param name="paramName">The name of the parameter the option was passed in.</param>
    /// <exception cref="ArgumentNullException">Thrown when the option is null.</exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when the value or label is empty or longer than 100 characters, the description is longer than 100
    ///     characters, or an emoji is set.
    /// </exception>
    public static void ValidateOption(IDiscordSelectOption option, string paramName)
    {
        ArgumentNullException.ThrowIfNull(option, paramName);
        if (string.IsNullOrEmpty(option.Value) || option.Value.Length > GroupOptionBuilder.MaxValueLength)
        {
            throw new ArgumentException($"The option value must be 1-{GroupOptionBuilder.MaxValueLength} characters.", paramName);
        }

        if (string.IsNullOrEmpty(option.Label) || option.Label.Length > GroupOptionBuilder.MaxLabelLength)
        {
            throw new ArgumentException($"The option label must be 1-{GroupOptionBuilder.MaxLabelLength} characters.", paramName);
        }

        if (option.Description?.Length > GroupOptionBuilder.MaxDescriptionLength)
        {
            throw new ArgumentException($"The option description can not be longer than {GroupOptionBuilder.MaxDescriptionLength} characters.", paramName);
        }

        if (option.Emoji is not null)
        {
            throw new ArgumentException("Radio group and checkbox group options do not support emojis.", paramName);
        }
    }

    /// <summary>
    ///     Ensures that every option has a unique value.
    /// </summary>
    /// <param name="options">The options to check.</param>
    /// <exception cref="ArgumentException">Thrown when two or more options have the same value.</exception>
    public static void EnsureUniqueValues(IEnumerable<IDiscordSelectOption> options)
    {
        var duplicate = options.GroupBy(option => option.Value).FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
        {
            throw new ArgumentException($"The option value '{duplicate.Key}' is used more than once, option values must be unique.");
        }
    }
}