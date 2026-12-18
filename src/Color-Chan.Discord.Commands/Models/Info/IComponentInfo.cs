using System.Collections.Generic;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Core.Common.API.DataModels;

namespace Color_Chan.Discord.Commands.Models.Info;

/// <summary>
///     Contains all the information about a component.
/// </summary>
public interface IComponentInfo
{
    /// <summary>
    ///     The custom ID of the component.
    /// </summary>
    string CustomId { get; set; }

    /// <summary>
    ///     The type of the component.
    /// </summary>
    DiscordComponentType Type { get; set; }

    /// <summary>
    ///     The <see cref="MethodInfo" /> containing the method of the component.
    /// </summary>
    MethodInfo ComponentMethod { get; set; }

    /// <summary>
    ///     The component module containing the <see cref="ComponentMethod" />.
    /// </summary>
    TypeInfo ParentModule { get; set; }

    /// <summary>
    ///     A <see cref="IEnumerable{T}" /> of <see cref="InteractionRequirementAttribute" />s containing all the requirements
    ///     to execute the component.
    /// </summary>
    IEnumerable<InteractionRequirementAttribute>? Requirements { get; set; }

    /// <summary>
    ///     How the component interaction is deferred before the method is executed.
    /// </summary>
    InteractionDeferSettings Defer { get; }
}