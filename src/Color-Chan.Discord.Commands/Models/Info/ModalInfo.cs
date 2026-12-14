using System.Collections.Generic;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;

namespace Color_Chan.Discord.Commands.Models.Info;

/// <inheritdoc />
public class ModalInfo : IModalInfo
{
    /// <summary>
    ///     Initializes a new instance of <see cref="ModalInfo" />.
    /// </summary>
    /// <param name="customId">The custom id of the modal.</param>
    /// <param name="modalMethod">The method that handles the submitted modal.</param>
    /// <param name="parentModule">The parent module of the method.</param>
    /// <param name="defer">How the modal submit interaction is deferred before the method is executed.</param>
    public ModalInfo(string customId, MethodInfo modalMethod, TypeInfo parentModule, InteractionDeferSettings defer)
    {
        CustomId = customId;
        ModalMethod = modalMethod;
        ParentModule = parentModule;
        Defer = defer;
    }

    /// <inheritdoc />
    public string CustomId { get; }

    /// <inheritdoc />
    public MethodInfo ModalMethod { get; }

    /// <inheritdoc />
    public TypeInfo ParentModule { get; }

    /// <inheritdoc />
    public IEnumerable<InteractionRequirementAttribute>? Requirements { get; init; }

    /// <inheritdoc />
    public InteractionDeferSettings Defer { get; }
}