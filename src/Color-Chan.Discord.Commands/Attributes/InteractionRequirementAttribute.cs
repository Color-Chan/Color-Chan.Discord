using System;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Attributes;

/// <summary>
///     Sets a requirement for an interaction request.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public abstract class InteractionRequirementAttribute : Attribute
{
    /// <summary>
    ///     Checks if a specific requirement for a interaction request has met.
    /// </summary>
    /// <param name="context">The <see cref="IInteractionContext" /> of the interaction request.</param>
    /// <param name="services">
    ///     The <see cref="IServiceProvider" /> containing all the necessary dependencies for the
    ///     interaction request.
    /// </param>
    /// <returns>
    ///     The result of the interaction request requirement.
    /// </returns>
    public abstract Task<Result> CheckRequirementAsync(IInteractionContext context, IServiceProvider services);

    /// <summary>
    ///     Called when the interaction request failed after this requirement was met.
    /// </summary>
    /// <remarks>
    ///     The interaction request failed when the interaction method returned an unsuccessful result, threw an
    ///     exception, or when a requirement that runs after this one was not met or threw an exception. Override this
    ///     method to undo side effects of <see cref="CheckRequirementAsync" />. The default implementation does nothing.
    /// </remarks>
    /// <param name="context">The <see cref="IInteractionContext" /> of the interaction request.</param>
    /// <param name="services">
    ///     The <see cref="IServiceProvider" /> containing all the necessary dependencies for the
    ///     interaction request.
    /// </param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to cancel handling the failure.</param>
    /// <returns>
    ///     A <see cref="Task" /> that completes when the failure has been handled.
    /// </returns>
    public virtual Task OnInteractionFailedAsync(IInteractionContext context, IServiceProvider services, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}