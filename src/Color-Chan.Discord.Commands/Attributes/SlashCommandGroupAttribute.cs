using System;
using System.Text.RegularExpressions;
using Color_Chan.Discord.Commands.Attributes.ProvidedRequirements;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;

namespace Color_Chan.Discord.Commands.Attributes;

/// <summary>
///     Makes a class or a method available as a sub command group.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SlashCommandGroupAttribute : Attribute
{
    private static readonly Regex CommandGroupNameRegex = new(@"^[\w-]{1,32}$", RegexOptions.Compiled, TimeSpan.FromMilliseconds(250));

    /// <summary>
    ///     Initializes a new instance of <see cref="SlashCommandGroupAttribute" />.
    /// </summary>
    /// <param name="name">The name of the command group.</param>
    /// <param name="description">The description of what the command group does.</param>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="name" /> or <paramref name="description" /> doesn't
    ///     match the command group name requirements.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="name" /> or <paramref name="description" /> is
    ///     null.
    /// </exception>
    public SlashCommandGroupAttribute(string name, string description)
    {
        if (name.Length is < 1 or > 32)
        {
            throw new ArgumentException("Command group names must be between 1 and 32 characters.");
        }

        // ReSharper disable once ConditionIsAlwaysTrueOrFalse
        if (description.Length is < 1 or > 100)
        {
            throw new ArgumentException("Command group descriptions must be between 1 and 100 characters.");
        }

        if (!CommandGroupNameRegex.IsMatch(name))
        {
            throw new ArgumentException("Command group names can not contain special characters and whitespaces");
        }

        Name = name ?? throw new ArgumentNullException(nameof(name), "Command group name can not be null");
        Description = description ?? throw new ArgumentNullException(nameof(description), "Command group description can not be null");
    }

    /// <summary>
    ///     The name of the command group.
    /// </summary>
    public string Name { get; }

    /// <summary>
    ///     The description of what the command group is.
    /// </summary>
    public string Description { get; }

    /// <summary>
    ///     The permissions a member needs to use the command. Everyone can use it when this is not set, and only
    ///     administrators can when it is set to <see cref="DiscordPermission.None" />.
    /// </summary>
    /// <remarks>
    ///     Discord doesn't check this in DMs, set <see cref="Contexts" /> to only allow the command in guilds.
    ///     Guilds can change who can use the command, add a <see cref="RequireUserPermissionAttribute" /> when the
    ///     permissions always have to be checked. Can only be used on a class, not on a sub command group.
    /// </remarks>
    public DiscordPermission DefaultMemberPermissions
    {
        get => ConfiguredDefaultMemberPermissions ?? DiscordPermission.None;
        init => ConfiguredDefaultMemberPermissions = value;
    }

    /// <summary>
    ///     Where the command can be used. Discord decides when this is not set.
    /// </summary>
    /// <remarks>
    ///     Ignored for guild commands. Can only be used on a class, not on a sub command group.
    /// </remarks>
    public DiscordInteractionContextType[]? Contexts { get; init; }

    /// <summary>
    ///     The installation types the command is available for. Discord uses the installation types of the application when
    ///     this is not set.
    /// </summary>
    /// <remarks>
    ///     Ignored for guild commands. Can only be used on a class, not on a sub command group.
    /// </remarks>
    public DiscordApplicationIntegrationType[]? IntegrationTypes { get; init; }

    /// <summary>
    ///     Whether the command is age-restricted. Default: false.
    /// </summary>
    /// <remarks>
    ///     Can only be used on a class, not on a sub command group.
    /// </remarks>
    public bool IsNsfw { get; init; }

    /// <summary>
    ///     The <see cref="DefaultMemberPermissions" />, or null when they are not set. Attribute arguments can't be null.
    /// </summary>
    internal DiscordPermission? ConfiguredDefaultMemberPermissions { get; private init; }

    /// <summary>
    ///     Whether a setting is used that discord only supports on top-level commands.
    /// </summary>
    internal bool HasTopLevelSettings => ConfiguredDefaultMemberPermissions is not null || Contexts is not null || IntegrationTypes is not null || IsNsfw;
}