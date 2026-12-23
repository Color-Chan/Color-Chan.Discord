using System;

namespace Color_Chan.Discord.Commands.Exceptions;

/// <summary>
///     An exception that should be thrown when a sub command or a sub command group uses a setting that discord only
///     supports on top-level commands.
/// </summary>
public class InvalidSlashCommandSettingsException : Exception
{
    /// <summary>
    ///     Initializes a new instance of <see cref="InvalidSlashCommandSettingsException" />.
    /// </summary>
    /// <param name="message">The exception message.</param>
    public InvalidSlashCommandSettingsException(string message) : base(message)
    {
    }
}