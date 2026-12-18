using Color_Chan.Discord.Commands.Models.Contexts;

namespace Color_Chan.Discord.Commands.Modules;

/// <summary>
///     The base class for all modal interaction modules.
/// </summary>
public class ModalInteractionModule : InteractionModule<IModalContext>, IModalInteractionModule
{
}