using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace ComponentsV2.Components;

/// <summary>
///     The component module for the example menu action items in an overflow menu.
/// </summary>
public class ExampleMenuActionComponent : ComponentInteractionModule
{
    public const string MenuActionId = "menu_action_example";

    /// <summary>
    ///     Handles a click on a menu action item with the id of <see cref="MenuActionId" />. The action that was picked
    ///     is passed as the first argument of the custom id, for example <c>menu_action_example;edit</c>.
    /// </summary>
    [Component(MenuActionId, DiscordComponentType.MenuActionItem)]
    public Task<Result<IDiscordInteractionResponse>> ExampleMenuActionAsync()
    {
        var action = Context.Args.FirstOrDefault() ?? "unknown";

        var responseBuilder = new InteractionResponseBuilder()
            .WithContent($"You picked the `{action}` action.")
            .MakePrivate();

        return Task.FromResult(FromSuccess(responseBuilder.Build()));
    }
}