using System;
using System.Text.RegularExpressions;
using Color_Chan.Discord.Commands.Attributes.ProvidedRequirements;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;

namespace Color_Chan.Discord.Commands.Attributes;

/// <summary>
///     Makes a method available as a global slash command.
/// </summary>
/// <example>
///     The following example will add the slash command `/ping` to the application.
///     <code language="cs">
///     public class PongCommands : SlashCommandModule
///     {
///         [SlashCommand("ping", "Ping Pong!")]
///         public Task&lt;Result&lt;IDiscordInteractionResponse&gt;&gt; PongAsync()
///         {
///             // Command code...
///         }
///     }
///     </code>
///     The following example will add the slash command `/rolename` to the application.
///     With a required string input.
///     <code language="cs">
///     public class RoleCommands : SlashCommandModule
///     {
///         [SlashCommand("rolename", "A role command")]
///         public Task&lt;Result&lt;IDiscordInteractionResponse&gt;&gt; RoleNameAsync
///         (
///             [SlashCommandOption("name", "The name of the new role.", true)]
///             string roleName
///         )
///         {
///             // Command code...
///         }
///     }
///     </code>
///     The following example will add the slash command `/role` to the application.
///     With a required role input. The given role will be added to the <see cref="IInteractionContext.Data" />,
///     <see cref="IDiscordInteractionRequest.Resolved" />, <see cref="IDiscordInteractionResolved.Roles" /> list.
///     <code language="cs">
///     public class RoleCommands : SlashCommandModule
///     {
///         [SlashCommand("role", "A role command")]
///         public Task&lt;Result&lt;IDiscordInteractionResponse&gt;&gt; RoleAsync
///         (
///             [SlashCommandOption("role", "A role.", true, DiscordApplicationCommandOptionType.Role)]
///             ulong roleId
///         )
///         {
///             // Command code...
///         }
///     }
///     </code>
///     Go to the samples solution folder to see more examples.
/// </example>
[AttributeUsage(AttributeTargets.Method)]
public class SlashCommandAttribute : Attribute
{
    private static readonly Regex CommandNameRegex = new(@"^[\w-]{1,32}$", RegexOptions.Compiled, TimeSpan.FromMilliseconds(250));

    /// <summary>
    ///     Initializes a new instance of <see cref="SlashCommandAttribute" />.
    /// </summary>
    /// <param name="name">The name of the command.</param>
    /// <param name="description">The description of what the command does.</param>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="name" /> or <paramref name="description" /> doesn't
    ///     match the command name requirements.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="name" /> or <paramref name="description" /> is
    ///     null.
    /// </exception>
    public SlashCommandAttribute(string name, string description)
    {
        if (name.Length is < 1 or > 32)
        {
            throw new ArgumentException("Command names must be between 1 and 32 characters.");
        }

        // ReSharper disable once ConditionIsAlwaysTrueOrFalse
        if (description.Length is < 1 or > 100)
        {
            throw new ArgumentException("Command descriptions must be between 1 and 100 characters.");
        }

        if (!CommandNameRegex.IsMatch(name))
        {
            throw new ArgumentException("Command names can not contain special characters and whitespaces");
        }

        Name = name ?? throw new ArgumentNullException(nameof(name), "Command name can not be null");
        Description = description ?? throw new ArgumentNullException(nameof(description), "Command description can not be null");
    }

    /// <summary>
    ///     Removed in v6, use <see cref="Defer" /> instead. Kept so old code fails with a migration hint.
    /// </summary>
    /// <param name="name">The name of the command.</param>
    /// <param name="description">The description of the command.</param>
    /// <param name="defaultPermission">Whether the command is enabled by default when the app is added to a guild.</param>
    /// <param name="acknowledge">Removed, use <see cref="Defer" /> instead.</param>
    /// <exception cref="NotSupportedException">Always thrown, this constructor can not be used.</exception>
    [Obsolete(
        "The acknowledge parameter was removed in v6. Use `Defer = InteractionDeferMode.ChannelMessage` instead. See https://discord-library.colorchan.com/articles/migration/v6.html",
        true
    )]
    // ReSharper disable once UnusedParameter.Global - kept so old code gets the migration hint.
    public SlashCommandAttribute(string name, string description, bool defaultPermission, bool acknowledge) : this(name, description)
    {
        throw new NotSupportedException("The acknowledge parameter was removed in v6, use Defer instead.");
    }

    /// <summary>
    ///     The name of the command.
    /// </summary>
    public string Name { get; }

    /// <summary>
    ///     The description of what the command does.
    /// </summary>
    public string Description { get; }

    /// <summary>
    ///     The permissions a member needs to use the command. Everyone can use it when this is not set, and only
    ///     administrators can when it is set to <see cref="DiscordPermission.None" />.
    /// </summary>
    /// <remarks>
    ///     Discord doesn't check this in DMs, set <see cref="Contexts" /> to only allow the command in guilds.
    ///     Guilds can change who can use the command, add a <see cref="RequireUserPermissionAttribute" /> when the
    ///     permissions always have to be checked. Can not be used on sub commands, set it on the class with the
    ///     <see cref="SlashCommandGroupAttribute" /> instead.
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
    ///     Ignored for guild commands. Can not be used on sub commands, set it on the class with the
    ///     <see cref="SlashCommandGroupAttribute" /> instead.
    /// </remarks>
    public DiscordInteractionContextType[]? Contexts { get; init; }

    /// <summary>
    ///     The installation types the command is available for. Discord uses the installation types of the application when
    ///     this is not set.
    /// </summary>
    /// <remarks>
    ///     Ignored for guild commands. Can not be used on sub commands, set it on the class with the
    ///     <see cref="SlashCommandGroupAttribute" /> instead.
    /// </remarks>
    public DiscordApplicationIntegrationType[]? IntegrationTypes { get; init; }

    /// <summary>
    ///     Whether the command is age-restricted. Default: false.
    /// </summary>
    /// <remarks>
    ///     Can not be used on sub commands, set it on the class with the <see cref="SlashCommandGroupAttribute" /> instead.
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

    /// <summary>
    ///     How the command is deferred before it is executed. Default: <see cref="InteractionDeferMode.None" />.
    /// </summary>
    /// <remarks>
    ///     <see cref="InteractionDeferMode.UpdateMessage" /> is only valid for components, the command is rejected when
    ///     the commands are loaded.
    /// </remarks>
    public InteractionDeferMode Defer { get; init; }

    /// <summary>
    ///     Whether the deferred response is only visible to the user who used the command. Default: false.
    /// </summary>
    /// <remarks>
    ///     Only valid with <see cref="InteractionDeferMode.ChannelMessage" />. Discord decides whether a message is
    ///     ephemeral when the interaction is deferred, the flags of the response returned later can not change it.
    /// </remarks>
    public bool Ephemeral { get; init; }
}