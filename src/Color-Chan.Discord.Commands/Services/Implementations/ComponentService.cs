using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services.Builders;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.Services.Implementations;

/// <inheritdoc />
public class ComponentService : IComponentService
{
    private readonly IComponentBuildService _componentBuildService;
    private readonly ConcurrentDictionary<string, IComponentInfo> _components = new();
    private readonly ILogger<ComponentService> _logger;
    private readonly IInteractionMethodExecutor _methodExecutor;

    /// <summary>
    ///     Initializes a new instance of <see cref="ComponentService" />.
    /// </summary>
    /// <param name="logger">The <see cref="ILogger" /> for <see cref="ComponentService" />.</param>
    /// <param name="componentBuildService">The build service that will build the <see cref="IComponentInfo" />s.</param>
    /// <param name="methodExecutor">The <see cref="IInteractionMethodExecutor" /> that executes the component methods.</param>
    public ComponentService(ILogger<ComponentService> logger, IComponentBuildService componentBuildService, IInteractionMethodExecutor methodExecutor)
    {
        _logger = logger;
        _componentBuildService = componentBuildService;
        _methodExecutor = methodExecutor;
    }

    /// <inheritdoc />
    public Task AddComponentsAsync(params Assembly[] assemblies)
    {
        _logger.LogDebug("Registering component interactions...");

        // Build all the component interactions.
        var componentInfos = _componentBuildService.BuildComponentInfos(assemblies);
        foreach (var componentInfo in componentInfos)
        {
            if (_components.TryAdd(componentInfo.CustomId, componentInfo))
            {
                continue;
            }

            // The component already existed.
            var registeringException = new Exception($"Failed to register component {componentInfo.CustomId}");
            _logger.LogError(registeringException, "Can not register multiple components with the same custom id");
            throw registeringException;
        }

        _logger.LogInformation("Registered {Count} components to the component registry", _components.Count.ToString());
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<Result<IDiscordInteractionResponse>> ExecuteComponentInteractionAsync(IComponentInfo componentInfo, IComponentContext context, IServiceProvider serviceProvider)
    {
        if (context.Data.CustomId is null)
        {
            throw new NullReferenceException(nameof(context.Data.CustomId));
        }

        _logger.LogInformation("Interaction: {Id} : Executing component {ComponentId}, args: {Args}", context.InteractionId, componentInfo.CustomId, context.Args);

        // Validate the types.
        if (context.Data.ComponentType != componentInfo.Type)
        {
            var error = new ErrorResult($"The component types do not match for {context.Data.CustomId} {context.Data.ComponentType}:{componentInfo.Type}");
            return Result<IDiscordInteractionResponse>.FromError(default, error);
        }

        // Todo: Pass down parsed arguments instead of having a string array on the context.
        return await _methodExecutor.ExecuteAsync(componentInfo.ComponentMethod, null, context, componentInfo.Requirements, serviceProvider).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public IComponentInfo? SearchComponent(string customId)
    {
        return _components.TryGetValue(customId, out var componentInfo) ? componentInfo : null;
    }
}