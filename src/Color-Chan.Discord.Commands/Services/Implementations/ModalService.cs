using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services.Builders;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.Services.Implementations;

/// <inheritdoc />
public class ModalService : IModalService
{
    private readonly ILogger<ModalService> _logger;
    private readonly IInteractionMethodExecutor _methodExecutor;
    private readonly IModalBuildService _modalBuildService;
    private readonly ConcurrentDictionary<string, IModalInfo> _modals = new();

    /// <summary>
    ///     Initializes a new instance of <see cref="ModalService" />.
    /// </summary>
    /// <param name="logger">The <see cref="ILogger" /> for <see cref="ModalService" />.</param>
    /// <param name="modalBuildService">The build service that will build the <see cref="IModalInfo" />s.</param>
    /// <param name="methodExecutor">The <see cref="IInteractionMethodExecutor" /> that executes the modal methods.</param>
    public ModalService(ILogger<ModalService> logger, IModalBuildService modalBuildService, IInteractionMethodExecutor methodExecutor)
    {
        _logger = logger;
        _modalBuildService = modalBuildService;
        _methodExecutor = methodExecutor;
    }

    /// <inheritdoc />
    public Task AddModalsAsync(params Assembly[] assemblies)
    {
        _logger.LogDebug("Registering modals...");

        foreach (var modalInfo in _modalBuildService.BuildModalInfos(assemblies))
        {
            if (_modals.TryAdd(modalInfo.CustomId, modalInfo))
            {
                continue;
            }

            var registeringException = new InvalidOperationException($"Failed to register modal {modalInfo.CustomId}, another modal handler already uses this custom id.");
            _logger.LogError(registeringException, "Can not register multiple modals with the same custom id");
            throw registeringException;
        }

        _logger.LogInformation("Registered {Count} modals to the modal registry", _modals.Count.ToString());
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<Result<IDiscordInteractionResponse>> ExecuteModalInteractionAsync(IModalInfo modalInfo, IModalContext context, IServiceProvider serviceProvider)
    {
        _logger.LogInformation("Interaction: {Id} : Executing modal {ModalId}, args: {Args}", context.InteractionId, modalInfo.CustomId, context.Args);
        return await _methodExecutor.ExecuteAsync(modalInfo.ModalMethod, null, context, modalInfo.Requirements, serviceProvider).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public IModalInfo? SearchModal(string customId)
    {
        return _modals.TryGetValue(customId, out var modalInfo) ? modalInfo : null;
    }
}