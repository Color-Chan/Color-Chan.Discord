using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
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
        // Enumerate the requirements once, they are used both to run the requirements and to notify them of a failure.
        var requirementList = requirements as IReadOnlyCollection<InteractionRequirementAttribute> ?? requirements?.ToList();

        // Create the module. This can fail, for example when one of its dependencies is not registered.
        IInteractionModule instance;
        try
        {
            instance = CreateModule(serviceProvider, method);
            context.MethodName = method.Name;
            instance.SetContext(context);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Interaction: {Id} : Exception thrown while creating the module of {MethodName}", context.InteractionId, method.Name);
            return Result<IDiscordInteractionResponse>.FromError(default, new ExceptionResult(e));
        }

        // Run the requirements.
        try
        {
            var requirementsResult = await _requirementService.ExecuteRequirementsAsync(requirementList, context, serviceProvider).ConfigureAwait(false);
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
        var result = await InvokeMethodAsync(method, instance, args, context).ConfigureAwait(false);
        if (!result.IsSuccessful)
        {
            await NotifyRequirementsOfFailureAsync(requirementList, context, serviceProvider).ConfigureAwait(false);
        }

        return result;
    }

    private async Task<Result<IDiscordInteractionResponse>> InvokeMethodAsync(MethodInfo method, IInteractionModule instance, object?[]? args, IInteractionContext context)
    {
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

    /// <summary>
    ///     Lets every requirement know that the interaction failed, so it can undo its side effects.
    /// </summary>
    /// <remarks>
    ///     Exceptions thrown by a requirement are logged and never replace the result of the interaction.
    /// </remarks>
    private async Task NotifyRequirementsOfFailureAsync(
        IEnumerable<InteractionRequirementAttribute>? requirements,
        IInteractionContext context,
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default
    )
    {
        if (requirements is null)
        {
            return;
        }

        foreach (var requirement in requirements)
        {
            try
            {
                await requirement.OnInteractionFailedAsync(context, serviceProvider, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                _logger.LogError(
                    e,
                    "Interaction: {Id} : Exception thrown while handling the failure in requirement {RequirementName}",
                    context.InteractionId,
                    requirement.GetType().Name
                );
            }
        }
    }

    private static IInteractionModule CreateModule(IServiceProvider serviceProvider, MemberInfo method)
    {
        // The reflected type is the module that is registered, the declaring type can be one of its base classes.
        var factory = ModuleFactories.GetOrAdd(method.ReflectedType!, CreateModuleFactory);
        if (factory(serviceProvider, null) is not IInteractionModule instance)
        {
            throw new ModuleCastNullReferenceException($"Failed to cast {method.ReflectedType?.Name} to {nameof(IInteractionModule)}");
        }

        return instance;
    }

    /// <summary>
    ///     Creates the factory that creates a module of <paramref name="moduleType" />.
    /// </summary>
    /// <param name="moduleType">The type of the module.</param>
    /// <returns>The <see cref="ObjectFactory" /> that creates the module.</returns>
    /// <remarks>
    ///     A precompiled factory can only be used when the module has a single public constructor. With more
    ///     constructors <see cref="ActivatorUtilities.CreateFactory" /> throws, while
    ///     <see cref="ActivatorUtilities.CreateInstance(IServiceProvider, Type, object[])" /> picks the constructor
    ///     with the most parameters it can resolve.
    /// </remarks>
    private static ObjectFactory CreateModuleFactory(Type moduleType)
    {
        if (moduleType.GetConstructors().Length == 1)
        {
            return ActivatorUtilities.CreateFactory(moduleType, Type.EmptyTypes);
        }

        return (serviceProvider, _) => ActivatorUtilities.CreateInstance(serviceProvider, moduleType);
    }
}