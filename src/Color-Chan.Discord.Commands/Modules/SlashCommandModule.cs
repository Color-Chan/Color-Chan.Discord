using Color_Chan.Discord.Commands.Models.Contexts;

namespace Color_Chan.Discord.Commands.Modules;

/// <summary>
///     The base class for all slash command modules.
/// </summary>
public class SlashCommandModule : InteractionModule<ISlashCommandContext>, ISlashCommandModule
{
}
