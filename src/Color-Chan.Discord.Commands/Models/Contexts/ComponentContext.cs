using System.Collections.Generic;

namespace Color_Chan.Discord.Commands.Models.Contexts;

/// <inheritdoc cref="IComponentContext" />
public class ComponentContext : InteractionContext, IComponentContext
{
    /// <summary>
    ///     The default constructor for the <see cref="ComponentContext"/> class.
    /// </summary>
    public ComponentContext()
    {
        
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ComponentContext"/> class by copying an interaction context.
    /// </summary>
    /// <param name="context">The interaction context to copy.</param>
    public ComponentContext(IInteractionContext context) : base(context)
    {
    }
    
    /// <inheritdoc />
    public List<string> Args { get; set; } = new();
}