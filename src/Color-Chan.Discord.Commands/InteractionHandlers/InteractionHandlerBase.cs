using System;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.Exceptions;
using Color_Chan.Discord.Commands.Extensions;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <summary>
///     The base class for interaction handlers that run user code: it creates the context, finds what to run,
///     acknowledges the interaction when needed, runs the pipelines and turns the result into a response.
/// </summary>
/// <typeparam name="TContext">The context type passed to the modules of this interaction type.</typeparam>
/// <typeparam name="TTarget">What the handler resolves and executes, e.g. a slash command or a component.</typeparam>
public abstract class InteractionHandlerBase<TContext, TTarget> : IInteractionHandler
    where TContext : IInteractionContext
{
    private readonly InteractionHandlerConfiguration _configuration;
    private readonly InteractionHandlerServices _services;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionHandlerBase{TContext,TTarget}" />.
    /// </summary>
    /// <param name="services">The shared handler services.</param>
    /// <param name="configuration">The configuration of this interaction type.</param>
    /// <param name="logger">The logger.</param>
    protected InteractionHandlerBase(InteractionHandlerServices services, InteractionHandlerConfiguration configuration, ILogger logger)
    {
        _services = services;
        _configuration = configuration;
        Logger = logger;
    }

    /// <summary>
    ///     The logger.
    /// </summary>
    protected ILogger Logger { get; }

    /// <inheritdoc />
    public abstract bool CanHandle(IDiscordInteraction interaction);

    /// <inheritdoc />
    public async Task<InternalInteractionResponse> HandleInteractionAsync(IDiscordInteraction interaction)
    {
        var context = CreateContext(await _services.ContextFactory.CreateAsync(interaction, _configuration).ConfigureAwait(false));

        var targetResult = ResolveTarget(context);
        if (!targetResult.IsSuccessful || targetResult.Entity is null)
        {
            Logger.LogWarning("Interaction: {Id} : Failed to resolve the {Type} interaction, reason: {ErrorReason}", interaction.Id, interaction.RequestType, targetResult.ErrorResult?.ErrorMessage);
            return OnFailure(targetResult.ErrorResult, false, interaction);
        }

        var target = targetResult.Entity;
        var defer = GetDeferSettings(target, context);
        var deferResponse = defer.ToDeferResponse();
        var acknowledged = deferResponse is not null && await _services.Acknowledger.AcknowledgeAsync(interaction, deferResponse).ConfigureAwait(false);

        Result<IDiscordInteractionResponse> result;
        try
        {
            result = await _services.PipelineRunner
                .RunAsync(context, () => ExecuteAsync(target, context, _services.ServiceProvider))
                .ConfigureAwait(false);
        }
        catch (Exception e)
        {
            // Turn the exception into a failed result, so an acknowledged interaction still gets its response edited.
            Logger.LogError(e, "Interaction: {Id} : Exception thrown while running the {Type} interaction", interaction.Id, interaction.RequestType);
            result = Result<IDiscordInteractionResponse>.FromError(default, new ExceptionResult(e));
        }

        var response = CreateResponse(result, acknowledged, defer, interaction);
        response.Defer = defer;
        return response;
    }

    /// <summary>
    ///     Creates the context of this interaction type from the shared interaction context.
    /// </summary>
    /// <param name="context">The shared interaction context.</param>
    /// <returns>The context passed to the pipelines and the module.</returns>
    protected abstract TContext CreateContext(IInteractionContext context);

    /// <summary>
    ///     Finds what has to be executed for the interaction.
    /// </summary>
    /// <param name="context">The context of the interaction.</param>
    /// <returns>
    ///     The target to execute, or an error result when nothing executable is registered for the interaction.
    /// </returns>
    protected abstract Result<TTarget> ResolveTarget(TContext context);

    /// <summary>
    ///     Gets how the interaction is deferred before it is executed.
    /// </summary>
    /// <param name="target">The target that will be executed.</param>
    /// <param name="context">The context of the interaction.</param>
    /// <returns>The <see cref="InteractionDeferSettings" /> to defer the interaction with.</returns>
    protected abstract InteractionDeferSettings GetDeferSettings(TTarget target, TContext context);

    /// <summary>
    ///     Executes the target. This is the innermost step of the pipelines.
    /// </summary>
    /// <param name="target">The target to execute.</param>
    /// <param name="context">The context of the interaction.</param>
    /// <param name="serviceProvider">The services the module is created with.</param>
    /// <returns>The result of the target.</returns>
    protected abstract Task<Result<IDiscordInteractionResponse>> ExecuteAsync(TTarget target, TContext context, IServiceProvider serviceProvider);

    /// <summary>
    ///     Called when the interaction returned successfully without a response.
    ///     By default this is handled as a failure, since most interaction types require a response.
    /// </summary>
    /// <param name="acknowledged">Whether the interaction was acknowledged.</param>
    /// <param name="defer">How the interaction was deferred.</param>
    /// <param name="interaction">The interaction.</param>
    /// <returns>The response to send.</returns>
    /// <exception cref="InteractionResultException">Thrown when the default error message is disabled.</exception>
    protected virtual InternalInteractionResponse OnEmptyResponse(bool acknowledged, InteractionDeferSettings defer, IDiscordInteraction interaction)
    {
        return OnFailure(new ErrorResult($"{interaction.RequestType} interaction {interaction.Id} returned no response."), acknowledged, interaction);
    }

    /// <summary>
    ///     Called when the interaction returned unsuccessfully.
    ///     By default this returns the default error message when it is enabled. Otherwise an acknowledged interaction
    ///     gets no response, and an interaction that was not acknowledged throws.
    /// </summary>
    /// <param name="errorResult">The error the interaction returned.</param>
    /// <param name="acknowledged">Whether the interaction was acknowledged.</param>
    /// <param name="interaction">The interaction.</param>
    /// <returns>The response to send.</returns>
    /// <exception cref="InteractionResultException">
    ///     Thrown when the default error message is disabled and the interaction was not acknowledged.
    /// </exception>
    protected virtual InternalInteractionResponse OnFailure(IErrorResult? errorResult, bool acknowledged, IDiscordInteraction interaction)
    {
        if (_configuration.SendDefaultErrorMessage)
        {
            Logger.LogWarning("Interaction: {Id} : Sending default error message", interaction.Id);
            return new InternalInteractionResponse(acknowledged, new InteractionResponseBuilder().DefaultErrorMessage());
        }

        Logger.LogError("Interaction: {Id} : Failed to handle {Type} interaction, reason: {ErrorReason}", interaction.Id, interaction.RequestType, errorResult?.ErrorMessage);

        // Discord already received the deferred response, so throwing would only turn the request into a 500.
        if (acknowledged)
        {
            return new InternalInteractionResponse(true, null);
        }

        throw new InteractionResultException($"Interaction request {interaction.Id} returned unsuccessfully, {errorResult?.ErrorMessage}");
    }

    private InternalInteractionResponse CreateResponse(Result<IDiscordInteractionResponse> result, bool acknowledged, InteractionDeferSettings defer, IDiscordInteraction interaction)
    {
        if (!result.IsSuccessful)
        {
            Logger.LogWarning("Interaction: {Id} : {Type} interaction returned unsuccessfully, reason: {ErrorReason}", interaction.Id, interaction.RequestType, result.ErrorResult?.ErrorMessage);
            return OnFailure(result.ErrorResult, acknowledged, interaction);
        }

        Logger.LogInformation("Interaction: {Id} : {Type} interaction returned successfully", interaction.Id, interaction.RequestType);
        return result.Entity is null
            ? OnEmptyResponse(acknowledged, defer, interaction)
            : new InternalInteractionResponse(acknowledged, result.Entity);
    }
}