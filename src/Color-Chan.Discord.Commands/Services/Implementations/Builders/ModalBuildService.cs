using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Commands.Services.Builders;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.Services.Implementations.Builders;

/// <inheritdoc />
public class ModalBuildService : IModalBuildService
{
    private readonly ILogger<ModalBuildService> _logger;
    private readonly IInteractionRequirementBuildService _requirementBuildService;

    /// <summary>
    ///     Initializes a new instance of <see cref="ModalBuildService" />.
    /// </summary>
    /// <param name="logger">The <see cref="ILogger" /> for <see cref="ModalBuildService" />.</param>
    /// <param name="requirementBuildService">
    ///     The <see cref="IInteractionRequirementBuildService" /> that will get and build the modal handler requirements.
    /// </param>
    public ModalBuildService(ILogger<ModalBuildService> logger, IInteractionRequirementBuildService requirementBuildService)
    {
        _logger = logger;
        _requirementBuildService = requirementBuildService;
    }

    /// <inheritdoc />
    public IEnumerable<IModalInfo> BuildModalInfos(params Assembly[] assemblies)
    {
        var validModals = new List<IModalInfo>();

        foreach (var assembly in assemblies)
        {
            _logger.LogInformation("Loading modals for assembly {AssemblyName}", assembly.FullName);

            foreach (var parentModule in GetModalModules(assembly))
            {
                foreach (var validMethod in GetValidModalMethods(parentModule))
                {
                    var modalAttribute = validMethod.GetCustomAttribute<ModalAttribute>();
                    if (modalAttribute is null)
                    {
                        throw new NullReferenceException(nameof(modalAttribute));
                    }

                    var modalInfo = new ModalInfo(
                        modalAttribute.CustomId,
                        validMethod,
                        parentModule,
                        InteractionDeferSettingsFactory.ForModal(modalAttribute, validMethod)
                    )
                    {
                        Requirements = _requirementBuildService.GetCommandRequirements(validMethod)
                    };
                    validModals.Add(modalInfo);
                    _logger.LogDebug("Found valid modal {Id} in modal module {ModuleName}", modalInfo.CustomId, parentModule.FullName);
                }
            }
        }

        return validModals;
    }

    /// <summary>
    ///     Gets the <see cref="TypeInfo" />s of all the classes that extend <see cref="IModalInteractionModule" />.
    /// </summary>
    /// <param name="assembly">The assembly where the <see cref="IModalInteractionModule" />s are located.</param>
    /// <returns>
    ///     The <see cref="TypeInfo" />s of all the classes that extend <see cref="IModalInteractionModule" />.
    /// </returns>
    private static IEnumerable<TypeInfo> GetModalModules(Assembly assembly)
    {
        return assembly.DefinedTypes
            .Where(typeInfo => typeInfo.IsPublic || typeInfo.IsNestedPublic)
            .Where(InteractionModuleReflection.IsValidModule<IModalInteractionModule>)
            .ToList();
    }

    /// <summary>
    ///     Get a <see cref="IEnumerable{T}" /> of <see cref="MethodInfo" />s containing only valid modal methods.
    /// </summary>
    /// <param name="parentModule">The class that contains the modal handlers.</param>
    /// <returns>
    ///     A <see cref="IEnumerable{T}" /> of <see cref="MethodInfo" />s containing only valid modal methods.
    /// </returns>
    private static IEnumerable<MethodInfo> GetValidModalMethods(IReflect parentModule)
    {
        return parentModule
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(InteractionModuleReflection.IsValidInteractionMethod<ModalAttribute>);
    }
}