using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Exceptions;
using Color_Chan.Discord.Commands.Models;

namespace Color_Chan.Discord.Commands.Services.Implementations.Builders;

/// <summary>
///     Creates and validates the <see cref="InteractionDeferSettings" /> of the interaction methods.
/// </summary>
internal static class InteractionDeferSettingsFactory
{
    /// <summary>
    ///     Creates the <see cref="InteractionDeferSettings" /> of a slash command.
    /// </summary>
    /// <param name="attribute">The <see cref="SlashCommandAttribute" /> of the command.</param>
    /// <param name="method">The command method.</param>
    /// <returns>The validated <see cref="InteractionDeferSettings" />.</returns>
    /// <exception cref="InvalidInteractionDeferException">
    ///     Thrown when the command uses <see cref="InteractionDeferMode.UpdateMessage" />, or is ephemeral without
    ///     <see cref="InteractionDeferMode.ChannelMessage" />.
    /// </exception>
    public static InteractionDeferSettings ForSlashCommand(SlashCommandAttribute attribute, MethodInfo method)
    {
        if (attribute.Defer == InteractionDeferMode.UpdateMessage)
        {
            throw new InvalidInteractionDeferException(
                $"Slash command {Describe(method)} can not use {nameof(InteractionDeferMode.UpdateMessage)}, it is only valid for components."
            );
        }

        return Create(attribute.Defer, attribute.Ephemeral, method);
    }

    /// <summary>
    ///     Creates the <see cref="InteractionDeferSettings" /> of a component.
    /// </summary>
    /// <param name="attribute">The <see cref="ComponentAttribute" /> of the component.</param>
    /// <param name="method">The component method.</param>
    /// <returns>The validated <see cref="InteractionDeferSettings" />.</returns>
    /// <exception cref="InvalidInteractionDeferException">
    ///     Thrown when the component is ephemeral without <see cref="InteractionDeferMode.ChannelMessage" />.
    /// </exception>
    public static InteractionDeferSettings ForComponent(ComponentAttribute attribute, MethodInfo method)
    {
        return Create(attribute.Defer, attribute.Ephemeral, method);
    }

    /// <summary>
    ///     Creates the <see cref="InteractionDeferSettings" /> of a modal handler.
    /// </summary>
    /// <param name="attribute">The <see cref="ModalAttribute" /> of the modal handler.</param>
    /// <param name="method">The modal handler method.</param>
    /// <returns>The validated <see cref="InteractionDeferSettings" />.</returns>
    /// <exception cref="InvalidInteractionDeferException">
    ///     Thrown when the modal handler is ephemeral without <see cref="InteractionDeferMode.ChannelMessage" />.
    /// </exception>
    public static InteractionDeferSettings ForModal(ModalAttribute attribute, MethodInfo method)
    {
        return Create(attribute.Defer, attribute.Ephemeral, method);
    }

    private static InteractionDeferSettings Create(InteractionDeferMode mode, bool ephemeral, MethodInfo method)
    {
        if (ephemeral && mode != InteractionDeferMode.ChannelMessage)
        {
            throw new InvalidInteractionDeferException(
                $"{Describe(method)} is ephemeral, which is only valid with {nameof(InteractionDeferMode)}.{nameof(InteractionDeferMode.ChannelMessage)}, not with {mode}."
            );
        }

        return new InteractionDeferSettings(mode, ephemeral);
    }

    private static string Describe(MethodInfo method)
    {
        return $"{method.DeclaringType?.Name}.{method.Name}";
    }
}