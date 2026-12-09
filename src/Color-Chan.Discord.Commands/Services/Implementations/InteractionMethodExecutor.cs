using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Exceptions;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.Services.Implementations;

/// <inheritdoc />
public class InteractionMethodExecutor : IInteractionMethodExecutor
{
    // Resolving a module's constructor uses reflection, so it is done once per module type.
    private static readonly ConcurrentDictionary<Type, ObjectFactory> ModuleFactories = new();

    private readonly ILogger<InteractionMethodExecutor> _logger;
    private readonly IInteractionRequirementService _requirementService;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionMethodExecutor" />.
    /// </summary>
    /// <param name="logger">The <see cref="ILogger" /> for <see cref="InteractionMethodExecutor" />.</param>
    /// <param name="requirementService">The service that runs the interaction requirements.</param>
    public InteractionMethodExecutor(ILogger<InteractionMethodExecutor> logger, IInteractionRequirementService requirementService)
    {
        _logger = logger;
        _requirementService = requirementService;
    }

    /// <inheritdoc />
    public async Task<Result<IDiscordInteractionResponse>> ExecuteAsync(
        MethodInfo method,
        object?[]? args,
        IInteractionContext context,
        IEnumerable<InteractionRequirementAttribute>? requirements,
        IServiceProvider serviceProvider
    )
    {
        var instance = CreateModule(serviceProvider, method);
        context.MethodName = method.Name;
        instance.SetContext(context);

        // Run the requirements.
        try
        {
            var requirementsResult = await _requirementService.ExecuteRequirementsAsync(requirements, context, serviceProvider).ConfigureAwait(false);
            if (!requirementsResult.IsSuccessful)
            {
                return Result<IDiscordInteractionResponse>.FromError(default, requirementsResult.ErrorResult);
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Interaction: {Id} : Exception thrown while running the requirements of {MethodName}", context.InteractionId, method.Name);
            return Result<IDiscordInteractionResponse>.FromError(default, new ExceptionResult(e.InnerException ?? e));
        }

        // Invoke the interaction method.
        try
        {
            if (method.Invoke(instance, args) is not Task<Result<IDiscordInteractionResponse>> task)
            {
                var errorMessage = $"Failed to cast {method.Name} to Task<Result<IDiscordInteractionResponse>>";
                _logger.LogWarning("Interaction: {Id} : {ErrorMessage}", context.InteractionId, errorMessage);
                return Result<IDiscordInteractionResponse>.FromError(default, new ErrorResult(errorMessage));
            }

            return await task.ConfigureAwait(false);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Interaction: {Id} : Exception thrown while running {MethodName}", context.InteractionId, method.Name);
            return Result<IDiscordInteractionResponse>.FromError(default, new ExceptionResult(e.InnerException ?? e));
        }
    }

    private static IInteractionModule CreateModule(IServiceProvider serviceProvider, MemberInfo method)
    {
        var factory = ModuleFactories.GetOrAdd(method.DeclaringType!, type => ActivatorUtilities.CreateFactory(type, Type.EmptyTypes));
        if (factory(serviceProvider, null) is not IInteractionModule instance)
            throw new ModuleCastNullReferenceException($"Failed to cast {method.DeclaringType?.Name} to {nameof(IInteractionModule)}");

        return instance;
    }
}