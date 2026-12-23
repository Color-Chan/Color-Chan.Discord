using System.Collections.Generic;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;

namespace Color_Chan.Discord.Commands.Models.Info;

/// <inheritdoc />
public class SlashCommandInfo : ISlashCommandInfo
{
    /// <summary>
    ///     Initializes a new instance of <see cref="SlashCommandInfo" />.
    /// </summary>
    /// <param name="name">The name of the command.</param>
    /// <param name="description">The description of the command.</param>
    /// <param name="command">The <see cref="MethodInfo" /> containing the method of the command.</param>
    /// <param name="module">The command module containing the <see cref="CommandMethod" />.</param>
    /// <param name="defer">How the command is deferred before it is executed.</param>
    public SlashCommandInfo(string name, string description, MethodInfo command, TypeInfo module, InteractionDeferSettings defer = default)
    {
        CommandName = name;
        Description = description;
        CommandMethod = command;
        ParentModule = module;
        Defer = defer;
    }

    /// <summary>
    ///     Initializes a new instance of <see cref="SlashCommandInfo" />.
    /// </summary>
    /// <param name="name">The name of the command.</param>
    /// <param name="description">The description of the command.</param>
    /// <param name="module">The command module containing the <see cref="CommandMethod" />.</param>
    public SlashCommandInfo(string name, string description, TypeInfo module)
    {
        CommandName = name;
        Description = description;
        ParentModule = module;
    }

    /// <inheritdoc />
    public string CommandName { get; set; }

    /// <inheritdoc />
    public string Description { get; set; }

    /// <inheritdoc />
    public DiscordPermission? DefaultMemberPermissions { get; set; }

    /// <inheritdoc />
    public IReadOnlyList<DiscordInteractionContextType>? Contexts { get; set; }

    /// <inheritdoc />
    public IReadOnlyList<DiscordApplicationIntegrationType>? IntegrationTypes { get; set; }

    /// <inheritdoc />
    public bool IsNsfw { get; set; }

    /// <inheritdoc />
    public MethodInfo? CommandMethod { get; set; }

    /// <inheritdoc />
    public TypeInfo ParentModule { get; set; }

    /// <inheritdoc />
    public InteractionDeferSettings Defer { get; }

    /// <inheritdoc />
    public IEnumerable<SlashCommandGuildAttribute>? Guilds { get; set; }

    /// <inheritdoc />
    public IEnumerable<InteractionRequirementAttribute>? Requirements { get; set; }

    /// <inheritdoc />
    public List<ISlashCommandOptionInfo>? CommandOptions { get; set; }
}