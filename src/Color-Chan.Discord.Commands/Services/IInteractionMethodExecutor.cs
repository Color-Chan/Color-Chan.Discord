using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Services;

/// <summary>
///     Executes a single interaction method (a slash command, a component, ...) on a new module instance.
/// </summary>
public interface IInteractionMethodExecutor
{
    /// <summary>
    ///     Creates the <see cref="IInteractionModule" /> that <paramref name="method" /> was retrieved from, sets its
    ///     context, runs the <paramref name="requirements" /> and then invokes the method.
    /// </summary>
    /// <param name="method">The interaction method to execute.</param>
    /// <param name="args">The arguments for <paramref name="method" />, or null when it has no parameters.</param>
    /// <param name="context">The context of the current interaction.</param>
    /// <param name="requirements">The requirements that have to pass before the method is invoked.</param>
    /// <param name="serviceProvider">The services used to create the module and run the requirements.</param>
    /// <returns>
    ///     The result of the interaction method, or an error result when a requirement failed or an exception was thrown.
    /// </returns>
    Task<Result<IDiscordInteractionResponse>> ExecuteAsync(
        MethodInfo method,
        object?[]? args,
        IInteractionContext context,
        IEnumerable<InteractionRequirementAttribute>? requirements,
        IServiceProvider serviceProvider
    );
}