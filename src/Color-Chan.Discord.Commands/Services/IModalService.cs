using System;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Services;

/// <summary>
///     Holds all methods to setup, build and execute modal handlers.
/// </summary>
public interface IModalService
{
    /// <summary>
    ///     Adds all modal handlers from the <paramref name="assemblies" /> to the modal registry.
    /// </summary>
    /// <param name="assemblies">The assemblies where the <see cref="IModalInteractionModule" />s are located.</param>
    /// <exception cref="InvalidOperationException">Thrown when 2 or more modal handlers have the same custom id.</exception>
    Task AddModalsAsync(params Assembly[] assemblies);

    /// <summary>
    ///     Executes a modal handler.
    /// </summary>
    /// <param name="modalInfo">The <see cref="IModalInfo" /> that will be executed.</param>
    /// <param name="context">The context of the interaction.</param>
    /// <param name="serviceProvider">The services needed for the interaction.</param>
    /// <returns>
    ///     The <see cref="Result" /> containing the result of the modal handler.
    /// </returns>
    Task<Result<IDiscordInteractionResponse>> ExecuteModalInteractionAsync(IModalInfo modalInfo, IModalContext context, IServiceProvider serviceProvider);

    /// <summary>
    ///     Search for a registered modal handler.
    /// </summary>
    /// <param name="customId">The <see cref="IModalInfo.CustomId" /> of the modal, without its arguments.</param>
    /// <returns>
    ///     The <see cref="IModalInfo" /> if one was found, otherwise null.
    /// </returns>
    IModalInfo? SearchModal(string customId);
}