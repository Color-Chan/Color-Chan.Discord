using System;
using Color_Chan.Discord.Commands.Models;

namespace Color_Chan.Discord.Commands.Attributes;

/// <summary>
///     Makes a method available as the handler of a submitted modal.
/// </summary>
/// <remarks>
///     The method must be in a class that extends <see cref="Modules.ModalInteractionModule" />.
/// </remarks>
[AttributeUsage(AttributeTargets.Method)]
public class ModalAttribute : Attribute
{
    /// <summary>
    ///     Initializes a new instance of <see cref="ModalAttribute" />.
    /// </summary>
    /// <param name="customId">The custom id of the modal that the underlying method will handle.</param>
    public ModalAttribute(string customId)
    {
        CustomId = customId;
    }

    /// <summary>
    ///     The developer-defined identifier of the modal, max 100 characters.
    /// </summary>
    public string CustomId { get; }

    /// <summary>
    ///     How the modal submit interaction is deferred before the method is executed. Default:
    ///     <see cref="InteractionDeferMode.None" />.
    /// </summary>
    /// <remarks>
    ///     <see cref="InteractionDeferMode.UpdateMessage" /> is only valid when the modal was opened from a component,
    ///     since only then there is a message to update. For a modal opened from a slash command the interaction is not
    ///     deferred and a warning is logged.
    /// </remarks>
    public InteractionDeferMode Defer { get; init; }

    /// <summary>
    ///     Whether the deferred response is only visible to the user who submitted the modal. Default: false.
    /// </summary>
    /// <remarks>
    ///     Only valid with <see cref="InteractionDeferMode.ChannelMessage" />. Discord decides whether a message is
    ///     ephemeral when the interaction is deferred, the flags of the response returned later can not change it.
    /// </remarks>
    public bool Ephemeral { get; init; }
}