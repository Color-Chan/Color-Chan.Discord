using System;
using Color_Chan.Discord.Commands.Models;

namespace Color_Chan.Discord.Commands.Exceptions;

/// <summary>
///     An exception that should be thrown when an interaction method has invalid <see cref="InteractionDeferSettings" />.
/// </summary>
public class InvalidInteractionDeferException : Exception
{
    /// <summary>
    ///     Initializes a new instance of <see cref="InvalidInteractionDeferException" />.
    /// </summary>
    /// <param name="message">The exception message.</param>
    public InvalidInteractionDeferException(string message) : base(message)
    {
    }
}
