using System.Collections.Generic;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;

namespace Color_Chan.Discord.Commands.Models.Info;

/// <summary>
///     An executable slash command: a top-level command, a sub command, or a sub command in a sub command group.
/// </summary>
/// <param name="Method">The command method that will be executed.</param>
/// <param name="Options">The options (parameters) of the command, in declaration order.</param>
/// <param name="Requirements">The requirements that have to pass before the command is executed.</param>
/// <param name="Acknowledge">Whether the interaction should be acknowledged before the command is executed.</param>
public sealed record SlashCommandTarget(
    MethodInfo Method,
    IReadOnlyList<ISlashCommandOptionInfo>? Options,
    IEnumerable<InteractionRequirementAttribute>? Requirements,
    bool Acknowledge
);
