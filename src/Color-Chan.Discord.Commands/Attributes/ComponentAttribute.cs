using System;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core.Common.API.DataModels;

namespace Color_Chan.Discord.Commands.Attributes;

/// <summary>
///     Makes a method available as a component interaction handler.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class ComponentAttribute : Attribute
{
    /// <summary>
    ///     Initializes a new instance of <see cref="ComponentAttribute" />.
    /// </summary>
    /// <param name="customId">The custom id of the component that the underlying method will handle.</param>
    /// <param name="type">The type of the component that will be handled.</param>
    public ComponentAttribute(string customId, DiscordComponentType type)
    {
        CustomId = customId;
        Type = type;
    }

    /// <summary>
    ///     The developer-defined identifier for the component, max 100 characters
    /// </summary>
    public string CustomId { get; }

    /// <summary>
    ///     The type of the component that will be handled.
    /// </summary>
    public DiscordComponentType Type { get; }

    /// <summary>
    ///     How the component interaction is deferred before the method is executed. Default:
    ///     <see cref="InteractionDeferMode.None" />.
    /// </summary>
    public InteractionDeferMode Defer { get; init; }

    /// <summary>
    ///     Whether the deferred response is only visible to the user who used the component. Default: false.
    /// </summary>
    /// <remarks>
    ///     Only valid with <see cref="InteractionDeferMode.ChannelMessage" />. Discord decides whether a message is
    ///     ephemeral when the interaction is deferred, the flags of the response returned later can not change it.
    /// </remarks>
    public bool Ephemeral { get; init; }
}