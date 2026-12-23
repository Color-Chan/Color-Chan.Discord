using System.Collections.Generic;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Services.Builders;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.Services.Implementations.Builders;

/// <inheritdoc />
public class InteractionRequirementBuildService : IInteractionRequirementBuildService
{
    private readonly ILogger<InteractionRequirementBuildService> _logger;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionRequirementBuildService" />.
    /// </summary>
    /// <param name="logger">The <see cref="ILogger" /> for <see cref="InteractionRequirementBuildService" />.</param>
    public InteractionRequirementBuildService(ILogger<InteractionRequirementBuildService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public IEnumerable<InteractionRequirementAttribute> GetCommandRequirements(MethodInfo command)
    {
        var attributes = new List<InteractionRequirementAttribute>();

        // The reflected type is the module that is registered, the declaring type can be one of its base classes.
        var parentAttributes = command.ReflectedType?.GetCustomAttributes<InteractionRequirementAttribute>();
        if (parentAttributes != null)
        {
            attributes.AddRange(parentAttributes);
        }

        var methodAttributes = command.GetCustomAttributes<InteractionRequirementAttribute>();
        attributes.AddRange(methodAttributes);

        _logger.LogDebug("Found {Count} requirements for command {MethodName}", attributes.Count.ToString(), command.Name);
        return attributes;
    }
}