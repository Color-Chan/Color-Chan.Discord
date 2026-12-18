using System.Collections.Generic;
using System.Linq;

namespace Color_Chan.Discord.Commands.Extensions;

/// <summary>
///     Splits the arguments off a custom id, shared by the component and modal handlers.
/// </summary>
internal static class CustomIdParser
{
    /// <summary>
    ///     Splits the arguments off the <paramref name="customId" /> and adds them to <paramref name="args" />.
    /// </summary>
    /// <param name="customId">The custom id, optionally followed by arguments.</param>
    /// <param name="separator">The character that separates the custom id and its arguments.</param>
    /// <param name="args">The list the arguments are added to.</param>
    /// <returns>The custom id without its arguments.</returns>
    public static string Parse(string customId, char separator, List<string> args)
    {
        if (!customId.Contains(separator))
        {
            return customId;
        }

        var customIdData = customId.Split(separator);
        args.AddRange(customIdData.Skip(1));

        return customIdData[0];
    }
}