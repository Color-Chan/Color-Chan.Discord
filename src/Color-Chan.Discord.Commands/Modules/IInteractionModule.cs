using Color_Chan.Discord.Commands.Models.Contexts;

namespace Color_Chan.Discord.Commands.Modules;

/// <summary>
///     The contract every interaction module implements, whatever kind of interaction it handles.
/// </summary>
public interface IInteractionModule
{
    /// <summary>
    ///     Sets the context of the interaction the module is about to handle.
    /// </summary>
    /// <param name="context">The context of the current interaction.</param>
    /// <exception cref="System.ArgumentNullException">When the given context was null.</exception>
    /// <exception cref="System.ArgumentException">When the context is not of the type the module expects.</exception>
    void SetContext(IInteractionContext context);
}
