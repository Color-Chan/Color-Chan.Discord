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
    ///     Removed in v6, use <see cref="Defer" /> instead. Kept so old code fails with a migration hint.
    /// </summary>
    /// <param name="customId">The custom id of the component that the underlying method will handle.</param>
    /// <param name="type">The type of the component that will be handled.</param>
    /// <param name="acknowledge">Removed, use <see cref="Defer" /> instead.</param>
    /// <param name="editOriginalMessage">Removed, use <see cref="Defer" /> instead.</param>
    /// <exception cref="NotSupportedException">Always thrown, this constructor can not be used.</exception>
    [Obsolete(
        "The acknowledge and editOriginalMessage parameters were removed in v6. Use `Defer = InteractionDeferMode.ChannelMessage` or `Defer = InteractionDeferMode.UpdateMessage` instead. See https://discord-library.colorchan.com/articles/migration/v6.html",
        true
    )]
    // ReSharper disable once UnusedParameter.Global - kept so old code gets the migration hint.
    public ComponentAttribute(string customId, DiscordComponentType type, bool acknowledge, bool editOriginalMessage = false) : this(customId, type)
    {
        throw new NotSupportedException("The acknowledge and editOriginalMessage parameters were removed in v6, use Defer instead.");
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