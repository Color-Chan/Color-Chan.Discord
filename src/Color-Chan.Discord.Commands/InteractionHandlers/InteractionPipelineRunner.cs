using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <inheritdoc />
public class InteractionPipelineRunner : IInteractionPipelineRunner
{
    private readonly IReadOnlyList<IInteractionPipeline> _pipelines;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionPipelineRunner" />.
    /// </summary>
    /// <param name="pipelines">The registered pipelines, in registration order.</param>
    public InteractionPipelineRunner(IEnumerable<IInteractionPipeline> pipelines)
    {
        _pipelines = pipelines.ToList();
    }

    /// <inheritdoc />
    public Task<Result<IDiscordInteractionResponse>> RunAsync(IInteractionContext context, InteractionHandlerDelegate handler)
    {
        return _pipelines
               .Aggregate(handler, (next, pipeline) => () => pipeline.HandleAsync(context, next))
               .Invoke();
    }
}
