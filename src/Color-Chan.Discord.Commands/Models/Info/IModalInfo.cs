using System.Collections.Generic;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;

namespace Color_Chan.Discord.Commands.Models.Info;

/// <summary>
///     Contains all the information about a modal handler.
/// </summary>
public interface IModalInfo
{
    /// <summary>
    ///     The custom ID of the modal.
    /// </summary>
    string CustomId { get; }

    /// <summary>
    ///     The <see cref="MethodInfo" /> of the method that handles the submitted modal.
    /// </summary>
    MethodInfo ModalMethod { get; }

    /// <summary>
    ///     The modal module containing the <see cref="ModalMethod" />.
    /// </summary>
    TypeInfo ParentModule { get; }

    /// <summary>
    ///     A <see cref="IEnumerable{T}" /> of <see cref="InteractionRequirementAttribute" />s containing all the requirements
    ///     to execute the modal handler.
    /// </summary>
    IEnumerable<InteractionRequirementAttribute>? Requirements { get; }

    /// <summary>
    ///     How the modal submit interaction is deferred before the method is executed.
    /// </summary>
    InteractionDeferSettings Defer { get; }
}