using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Exceptions;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services.Builders;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.Services.Implementations;

/// <inheritdoc />
public class SlashCommandService : ISlashCommandService
{
    private readonly ISlashCommandAutoSyncService _commandAutoSyncService;
    private readonly ILogger<SlashCommandService> _logger;
    private readonly IInteractionMethodExecutor _methodExecutor;
    private readonly ISlashCommandBuildService _slashCommandBuildService;
    private readonly ConcurrentDictionary<string, ISlashCommandInfo> _slashCommands = new();

    /// <summary>
    ///     Initializes a new instance of <see cref="SlashCommandService" />.
    /// </summary>
    /// <param name="logger">The <see cref="ILogger" /> for <see cref="SlashCommandService" />.</param>
    /// <param name="slashCommandBuildService">
    ///     The <see cref="ISlashCommandBuildService" /> that will get and build the
    ///     commands.
    /// </param>
    /// <param name="methodExecutor">The <see cref="IInteractionMethodExecutor" /> that executes the command methods.</param>
    /// <param name="commandAutoSyncService">
    ///     The <see cref="ISlashCommandAutoSyncService" /> that handles all the syncing of
    ///     the slash commands.
    /// </param>
    public SlashCommandService(
        ILogger<SlashCommandService> logger,
        ISlashCommandBuildService slashCommandBuildService,
        IInteractionMethodExecutor methodExecutor,
        ISlashCommandAutoSyncService commandAutoSyncService
    )
    {
        _logger = logger;
        _slashCommandBuildService = slashCommandBuildService;
        _methodExecutor = methodExecutor;
        _commandAutoSyncService = commandAutoSyncService;
    }

    /// <inheritdoc />
    public async Task AddInteractionCommandsAsync(params Assembly[] assemblies)
    {
        _logger.LogDebug("Registering slash commands...");

        // Build all commands in a specific assembly.
        var commandInfos = _slashCommandBuildService.BuildSlashCommandInfos(assemblies);
        foreach (var (key, commandInfo) in commandInfos)
        {
            if (_slashCommands.TryAdd(key, commandInfo))
            {
                continue;
            }

            // The command already existed.
            var registeringException = new Exception($"Failed to register slash command {commandInfo.CommandName}");
            _logger.LogError(registeringException, "Can not register multiple commands with the same name");
            throw registeringException;
        }

        _logger.LogInformation("Registered {Count} slash commands to the command registry", _slashCommands.Count.ToString());

        var result = await _commandAutoSyncService.UpdateApplicationCommandsAsync(_slashCommands.Select(x => x.Value)).ConfigureAwait(false);
        if (!result.IsSuccessful)
        {
            throw new UpdateSlashCommandException(result.ErrorResult?.ErrorMessage ?? "Failed to sync the slash command to discord.");
        }
    }

    /// <inheritdoc />
    public SlashCommandTarget? FindCommand(IReadOnlyList<string> names)
    {
        if (names.Count is < 1 or > 3 || !_slashCommands.TryGetValue(names[0], out var command))
        {
            return null;
        }

        if (names.Count == 1)
        {
            return command.CommandMethod is null
                ? null
                : new SlashCommandTarget(command.CommandMethod, command.CommandOptions, command.Requirements, command.Defer);
        }

        // Walk down the sub command group and/or sub command.
        ISlashCommandOptionInfo? option = null;
        var children = command.CommandOptions;
        foreach (var name in names.Skip(1))
        {
            option = children?.FirstOrDefault(x => x.Name == name);
            children = option?.CommandOptions;
        }

        return option?.CommandMethod is null
            ? null
            : new SlashCommandTarget(option.CommandMethod, option.CommandOptions, option.Requirements, option.Defer);
    }

    /// <inheritdoc />
    public Task<Result<IDiscordInteractionResponse>> ExecuteSlashCommandAsync(
        SlashCommandTarget target,
        ISlashCommandContext context,
        IReadOnlyList<IDiscordInteractionOption>? suppliedOptions = null,
        IServiceProvider? serviceProvider = null
    )
    {
        _logger.LogInformation("Interaction: {Id} : Executing slash command {Name}", context.InteractionId, context.SlashCommandName);

        // Bind the supplied options to the command parameters by name, in declaration order.
        var commandOptions = target.Options ?? [];
        var args = commandOptions
            .Select(option => suppliedOptions?.FirstOrDefault(x => x.Name == option.Name)?.Value)
            .ToArray();

        return _methodExecutor.ExecuteAsync(target.Method, args, context, target.Requirements, serviceProvider ?? DefaultServiceProvider.Instance);
    }
}