using System;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <summary>
///     The services every <see cref="InteractionHandlerBase{TContext,TTarget}" /> needs, bundled so handler
///     constructors stay short.
/// </summary>
public class InteractionHandlerServices
{
    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionHandlerServices" />.
    /// </summary>
    /// <param name="contextFactory">Creates the context of an interaction.</param>
    /// <param name="acknowledger">Acknowledges (defers) an interaction.</param>
    /// <param name="pipelineRunner">Runs the registered pipelines around an interaction.</param>
    /// <param name="serviceProvider">The services the interaction modules are created with.</param>
    public InteractionHandlerServices(
        IInteractionContextFactory contextFactory,
        IInteractionAcknowledger acknowledger,
        IInteractionPipelineRunner pipelineRunner,
        IServiceProvider serviceProvider
    )
    {
        ContextFactory = contextFactory;
        Acknowledger = acknowledger;
        PipelineRunner = pipelineRunner;
        ServiceProvider = serviceProvider;
    }

    /// <summary>
    ///     Creates the context of an interaction.
    /// </summary>
    public IInteractionContextFactory ContextFactory { get; }

    /// <summary>
    ///     Acknowledges (defers) an interaction.
    /// </summary>
    public IInteractionAcknowledger Acknowledger { get; }

    /// <summary>
    ///     Runs the registered pipelines around an interaction.
    /// </summary>
    public IInteractionPipelineRunner PipelineRunner { get; }

    /// <summary>
    ///     The services the interaction modules are created with.
    /// </summary>
    public IServiceProvider ServiceProvider { get; }
}