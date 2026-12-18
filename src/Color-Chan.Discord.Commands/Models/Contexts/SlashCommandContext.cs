using System.Collections.Generic;

namespace Color_Chan.Discord.Commands.Models.Contexts;

/// <inheritdoc cref="ISlashCommandContext" />
public class SlashCommandContext : InteractionContext, ISlashCommandContext
{
    /// <summary>
    ///     The default constructor for the <see cref="SlashCommandContext" /> class.
    /// </summary>
    public SlashCommandContext()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="SlashCommandContext" /> class by copying an interaction context.
    /// </summary>
    /// <param name="context">The interaction context to copy.</param>
    public SlashCommandContext(IInteractionContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public IEnumerable<string> SlashCommandName { get; set; } = null!;
}