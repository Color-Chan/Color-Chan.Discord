using Color_Chan.Discord.Commands.Models.Contexts;

namespace Color_Chan.Discord.Commands.Modules;

/// <summary>
///     The base class for all component interaction modules.
/// </summary>
public class ComponentInteractionModule : InteractionModule<IComponentContext>, IComponentInteractionModule
{
}
