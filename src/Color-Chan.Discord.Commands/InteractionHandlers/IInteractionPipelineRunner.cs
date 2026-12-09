using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <summary>
///     Runs the registered <see cref="IInteractionPipeline" />s around an interaction.
/// </summary>
public interface IInteractionPipelineRunner
{
    /// <summary>
    ///     Runs every registered <see cref="IInteractionPipeline" /> around <paramref name="handler" />.
    ///     The last registered pipeline is the outermost one.
    /// </summary>
    /// <param name="context">The context of the current interaction.</param>
    /// <param name="handler">The innermost step: the interaction itself.</param>
    /// <returns>The result of the pipelines and the interaction.</returns>
    Task<Result<IDiscordInteractionResponse>> RunAsync(IInteractionContext context, InteractionHandlerDelegate handler);
}
