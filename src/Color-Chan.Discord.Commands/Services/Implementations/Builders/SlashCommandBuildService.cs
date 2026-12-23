using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Exceptions;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Commands.Services.Builders;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.Params.Application;
using Color_Chan.Discord.Core.Common.Models;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Commands.Services.Implementations.Builders;

/// <inheritdoc />
public class SlashCommandBuildService : ISlashCommandBuildService
{
    private readonly ISlashCommandGuildBuildService _guildBuildService;
    private readonly ILogger<SlashCommandBuildService> _logger;
    private readonly ISlashCommandOptionBuildService _optionBuildService;
    private readonly IInteractionRequirementBuildService _requirementBuildService;

    /// <summary>
    ///     Initializes a new instance of <see cref="SlashCommandBuildService" />.
    /// </summary>
    /// <param name="requirementBuildService">
    ///     The <see cref="IInteractionRequirementBuildService" /> that will get and build
    ///     the command requirements.
    /// </param>
    /// <param name="guildBuildService">
    ///     The <see cref="ISlashCommandGuildBuildService" /> that will get and build the guild
    ///     attributes.
    /// </param>
    /// <param name="logger">The <see cref="ILogger" /> for <see cref="SlashCommandBuildService" />.</param>
    /// <param name="optionBuildService">
    ///     The <see cref="ISlashCommandOptionBuildService" /> that will get and build the
    ///     <see cref="ISlashCommandOptionInfo" />s.
    /// </param>
    public SlashCommandBuildService(
        IInteractionRequirementBuildService requirementBuildService,
        ISlashCommandGuildBuildService guildBuildService,
        ILogger<SlashCommandBuildService> logger,
        ISlashCommandOptionBuildService optionBuildService
    )
    {
        _requirementBuildService = requirementBuildService;
        _guildBuildService = guildBuildService;
        _logger = logger;
        _optionBuildService = optionBuildService;
    }

    /// <inheritdoc />
    public IReadOnlyList<KeyValuePair<string, ISlashCommandInfo>> BuildSlashCommandInfos(params Assembly[] assemblies)
    {
        var validCommands = new List<KeyValuePair<string, ISlashCommandInfo>>();

        foreach (var assembly in assemblies)
        {
            _logger.LogInformation("Loading interaction commands for assembly {AssemblyName}", assembly.FullName);

            foreach (var parentModule in GetSlashCommandModules(assembly))
            {
                if (IsValidCommandGroupModuleDefinition(parentModule))
                {
                    var groupAttribute = parentModule.GetCustomAttribute<SlashCommandGroupAttribute>();
                    if (groupAttribute is null)
                    {
                        _logger.LogWarning("Can not load command group {ModuleName} since it doesn't have the SlashCommandGroupAttribute attribute", parentModule.Name);
                        continue;
                    }

                    var commandInfoKeyValuePair = BuildCommandGroupInfoKeyValuePair(groupAttribute, parentModule);
                    validCommands.Add(commandInfoKeyValuePair);
                    _logger.LogDebug("Found valid command in command module {TopLevelCommandName}", commandInfoKeyValuePair.Key);
                }

                // The command is not a sub command / group.

                foreach (var validMethod in GetValidSlashCommandsMethods(parentModule))
                {
                    var commandInfoKeyValuePair = BuildCommandInfoKeyValuePair(validMethod, parentModule);

                    if (!commandInfoKeyValuePair.HasValue)
                    {
                        continue;
                    }

                    validCommands.Add(commandInfoKeyValuePair.Value);
                    _logger.LogDebug("Found valid command in command module {TopLevelCommandName}", commandInfoKeyValuePair.Value.Key);
                }
            }

            _logger.LogDebug("Found {CommandCount} valid commands in assembly {AssemblyName}", validCommands.Count.ToString(), assembly.FullName);
        }

        return validCommands;
    }

    /// <inheritdoc />
    public IEnumerable<TypeInfo> GetSlashCommandModules(Assembly assembly)
    {
        var result = new List<TypeInfo>();

        foreach (var typeInfo in assembly.DefinedTypes)
        {
            if (!typeInfo.IsPublic && !typeInfo.IsNestedPublic)
            {
                continue;
            }

            if (InteractionModuleReflection.IsValidModule<ISlashCommandModule>(typeInfo))
            {
                result.Add(typeInfo);
            }
        }

        return result;
    }

    /// <inheritdoc />
    public IEnumerable<DiscordCreateApplicationCommand> BuildSlashCommandsParams(IEnumerable<ISlashCommandInfo> commandInfos)
    {
        var applicationCommandParams = new List<DiscordCreateApplicationCommand>();

        foreach (var commandInfo in commandInfos)
        {
            var options = _optionBuildService.BuildSlashCommandsOptions(commandInfo.CommandOptions);
            var command = new DiscordCreateApplicationCommand
            {
                Name = commandInfo.CommandName,
                Description = commandInfo.Description,
                Options = options,
                DefaultMemberPermissions = commandInfo.DefaultMemberPermissions,
                IsNsfw = commandInfo.IsNsfw
            };

            if (commandInfo.Guilds is null || !commandInfo.Guilds.Any())
            {
                // Null has to be sent for the contexts, or discord keeps the old value when they are removed from the attribute.
                command = command with
                {
                    Contexts = new Optional<IReadOnlyList<DiscordInteractionContextType>?>(commandInfo.Contexts),
                    IntegrationTypes = commandInfo.IntegrationTypes
                };
            }
            else if (commandInfo.Contexts is not null || commandInfo.IntegrationTypes is not null)
            {
                _logger.LogWarning("Ignoring the contexts and integration types of command {CommandName}, discord only supports them for global commands", commandInfo.CommandName);
            }

            applicationCommandParams.Add(command);
        }

        return applicationCommandParams;
    }

    /// <summary>
    ///     Build a <see cref="KeyValuePair{TKey,TValue}" /> of <see cref="string" />, <see cref="ISlashCommandInfo" /> for a
    ///     command.
    /// </summary>
    /// <param name="validMethod">The command method.</param>
    /// <param name="parentModule">The <see cref="TypeInfo" /> of the module that owns the <paramref name="validMethod" />.</param>
    /// <returns>
    ///     A <see cref="KeyValuePair{TKey,TValue}" /> of <see cref="string" />, <see cref="ISlashCommandInfo" /> for a
    ///     command.
    /// </returns>
    private KeyValuePair<string, ISlashCommandInfo>? BuildCommandInfoKeyValuePair(MethodInfo validMethod, TypeInfo parentModule)
    {
        var commandAttribute = validMethod.GetCustomAttribute<SlashCommandAttribute>();
        if (commandAttribute is not null)
        {
            if (validMethod.GetCustomAttribute<SlashCommandGroupAttribute>() is { HasTopLevelSettings: true })
            {
                throw new InvalidSlashCommandSettingsException(
                    $"The {nameof(SlashCommandGroupAttribute)} on {parentModule.Name}.{validMethod.Name} is not used, because the command module is not a command group. Set its settings on the {nameof(SlashCommandAttribute)} instead."
                );
            }

            var commandInfo = new SlashCommandInfo(
                commandAttribute.Name,
                commandAttribute.Description,
                validMethod,
                parentModule,
                InteractionDeferSettingsFactory.ForSlashCommand(commandAttribute, validMethod)
            )
            {
                DefaultMemberPermissions = commandAttribute.ConfiguredDefaultMemberPermissions,
                Contexts = commandAttribute.Contexts,
                IntegrationTypes = commandAttribute.IntegrationTypes,
                IsNsfw = commandAttribute.IsNsfw,
                Guilds = _guildBuildService.GetCommandGuilds(validMethod),
                CommandOptions = _optionBuildService.GetCommandOptions(validMethod).ToList(),
                Requirements = _requirementBuildService.GetCommandRequirements(validMethod)
            };
            return new KeyValuePair<string, ISlashCommandInfo>(commandAttribute.Name, commandInfo);
        }

        _logger.LogWarning("Can not load command {CommandName} since it doesn't have the SlashCommandAttribute attribute", validMethod.Name);
        return null;
    }

    private KeyValuePair<string, ISlashCommandInfo> BuildCommandGroupInfoKeyValuePair(SlashCommandGroupAttribute groupAttribute, TypeInfo parentModule)
    {
        // Build the command group.
        var commandGroup = new SlashCommandInfo(groupAttribute.Name, groupAttribute.Description, parentModule)
        {
            DefaultMemberPermissions = groupAttribute.ConfiguredDefaultMemberPermissions,
            Contexts = groupAttribute.Contexts,
            IntegrationTypes = groupAttribute.IntegrationTypes,
            IsNsfw = groupAttribute.IsNsfw,
            CommandOptions = new List<ISlashCommandOptionInfo>(),
            Guilds = _guildBuildService.GetCommandGuilds(parentModule)
        };
        var rawValidCommands = GetValidSubSlashCommandsMethods(parentModule);

        // Get all the sub commands.
        foreach (var rawValidCommand in rawValidCommands)
        {
            var subCommandGroupAttribute = rawValidCommand.GetCustomAttribute<SlashCommandGroupAttribute>();
            var subCommandAttribute = rawValidCommand.GetCustomAttribute<SlashCommandAttribute>();

            if (subCommandAttribute is null)
            {
                _logger.LogWarning("Can not load command {CommandName} since it doesn't have the SlashCommandAttribute attribute", rawValidCommand.Name);
                continue;
            }

            if (_guildBuildService.GetCommandGuilds(rawValidCommand, false).Any())
            {
                throw new InvalidGuildSlashCommandException("A sub command can not be set to a specific guild. Add the attribute to the command module instead.");
            }

            if (subCommandAttribute.HasTopLevelSettings || subCommandGroupAttribute is { HasTopLevelSettings: true })
            {
                throw new InvalidSlashCommandSettingsException(
                    $"Sub command {parentModule.Name}.{rawValidCommand.Name} can not have its own default member permissions, contexts, integration types or age restriction. Set them on the command module instead."
                );
            }

            // Build the sub command.
            var commandRequirements = _requirementBuildService.GetCommandRequirements(rawValidCommand);
            var options = _optionBuildService.GetCommandOptions(rawValidCommand);
            var subCommand = new SlashCommandOptionInfo(
                subCommandAttribute.Name,
                subCommandAttribute.Description,
                InteractionDeferSettingsFactory.ForSlashCommand(subCommandAttribute, rawValidCommand),
                rawValidCommand,
                parentModule,
                commandRequirements,
                options.ToList()
            );

            // Check if the command doesn't belong to a sub command group.
            if (subCommandGroupAttribute is null)
            {
                commandGroup.CommandOptions.Add(subCommand);
                continue;
            }

            // The command belongs to a sub command group.
            // Check if the sub command group already exists.
            var existingGroup = commandGroup.CommandOptions.FirstOrDefault(x => x.Name.Equals(subCommandGroupAttribute.Name));
            if (existingGroup is not null)
            {
                // Command group does exist.
                existingGroup.CommandOptions ??= new List<ISlashCommandOptionInfo>();
                existingGroup.CommandOptions.Add(subCommand);
                continue;
            }

            // Command group does not exist.
            var subGroup = new SlashCommandOptionInfo(subCommandGroupAttribute.Name, subCommandGroupAttribute.Description, DiscordApplicationCommandOptionType.SubCommandGroup)
            {
                CommandOptions = new List<ISlashCommandOptionInfo>
                {
                    subCommand
                }
            };

            commandGroup.CommandOptions.Add(subGroup);
        }

        return new KeyValuePair<string, ISlashCommandInfo>(commandGroup.CommandName, commandGroup);
    }

    /// <summary>
    ///     Get a <see cref="IEnumerable{T}" /> of <see cref="MethodInfo" />s containing only valid commands methods.
    /// </summary>
    /// <param name="parentModule">The class that contains the slash commands.</param>
    /// <returns>
    ///     A <see cref="IEnumerable{T}" /> of <see cref="MethodInfo" />s containing only valid commands methods.
    /// </returns>
    private IEnumerable<MethodInfo> GetValidSlashCommandsMethods(Type parentModule)
    {
        if (IsValidCommandGroupModuleDefinition(parentModule))
        {
            return new List<MethodInfo>();
        }

        return parentModule
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(InteractionModuleReflection.IsValidInteractionMethod<SlashCommandAttribute>);
    }

    /// <summary>
    ///     Get a <see cref="IEnumerable{T}" /> of <see cref="MethodInfo" />s containing only valid sub commands methods.
    /// </summary>
    /// <param name="parentModule">The class that contains the sub slash commands.</param>
    /// <returns>
    ///     A <see cref="IEnumerable{T}" /> of <see cref="MethodInfo" />s containing only sub valid commands methods.
    /// </returns>
    private IEnumerable<MethodInfo> GetValidSubSlashCommandsMethods(Type parentModule)
    {
        if (!IsValidCommandGroupModuleDefinition(parentModule))
        {
            return new List<MethodInfo>();
        }

        return parentModule
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(InteractionModuleReflection.IsValidInteractionMethod<SlashCommandAttribute>);
    }

    /// <summary>
    ///     Checks whether or not a command group is valid.
    /// </summary>
    /// <param name="parentModule">The class that contains the slash commands.</param>
    /// <returns>
    ///     Whether or not a command group is valid.
    /// </returns>
    private static bool IsValidCommandGroupModuleDefinition(Type parentModule)
    {
        return parentModule.IsDefined(typeof(SlashCommandGroupAttribute)) && !parentModule.IsGenericType;
    }
}