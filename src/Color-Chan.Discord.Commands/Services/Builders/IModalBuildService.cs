using System;
using System.Collections.Generic;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Models.Info;

namespace Color_Chan.Discord.Commands.Services.Builders;

/// <summary>
///     Holds all the methods to build the <see cref="IModalInfo" />s.
/// </summary>
public interface IModalBuildService
{
    /// <summary>
    ///     Builds all the <see cref="IModalInfo" />s of the <paramref name="assemblies" />.
    /// </summary>
    /// <param name="assemblies">The assemblies where the modal handlers are located.</param>
    /// <returns>
    ///     All the <see cref="IModalInfo" />s in the provided <paramref name="assemblies" />.
    /// </returns>
    /// <exception cref="NullReferenceException">Thrown when a valid method did not have a <see cref="ModalAttribute" />.</exception>
    IEnumerable<IModalInfo> BuildModalInfos(params Assembly[] assemblies);
}