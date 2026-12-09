using System;
using Color_Chan.Discord.Commands.Models.Contexts;

namespace Color_Chan.Discord.Commands.Modules;

/// <summary>
///     The base class for an interaction module with a typed <see cref="Context" />.
/// </summary>
/// <typeparam name="TContext">The type of context the module receives.</typeparam>
public abstract class InteractionModule<TContext> : InteractionModuleBase, IInteractionModule
    where TContext : class, IInteractionContext
{
    /// <summary>
    ///     The context of the current interaction.
    /// </summary>
    protected TContext Context { get; private set; } = null!;

    /// <inheritdoc />
    public void SetContext(IInteractionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Context = context as TContext
                  ?? throw new ArgumentException($"Expected a context of type {typeof(TContext).Name}, got {context.GetType().Name}.", nameof(context));
    }
}
