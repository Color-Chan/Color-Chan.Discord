# Collapsibles and overflow menus

Collapsibles and overflow menus are message components. Like the other components v2 layouts, they only work in a
message sent with the `DiscordMessageFlags.IsComponentV2` flag.

- A **collapsible** groups components into items the user can expand and collapse.
- An **overflow menu** is a button that opens a menu of **menu action items**. Clicking an item sends an interaction,
  like a button.

The types live in these namespaces:

- `Color_Chan.Discord.Commands.MessageBuilders.Components`: `CollapsibleComponentBuilder`, `CollapsibleItemBuilder`,
  `OverflowMenuComponentBuilder`, `OverflowMenuGroupBuilder`, `MenuActionItemComponentBuilder`
- `Color_Chan.Discord.Core.Common.API.DataModels`: `DiscordComponentType`, `DiscordMenuActionItemStyle`

The full examples are in the `samples/ComponentsV2` project.

## Collapsibles

A collapsible holds 1 to 10 items. Each item has a label, an optional description, and at least one component that is
shown when the item is expanded. An item can contain action rows, sections, text displays, media galleries, files and
separators. Set `WithExpanded(true)` to show an item expanded when the message is sent.

```csharp
[SlashCommand("faq", "Show the frequently asked questions.")]
public Task<Result<IDiscordInteractionResponse>> FaqAsync()
{
    var collapsible = new CollapsibleComponentBuilder()
        .WithItem(
            new CollapsibleItemBuilder()
                .WithLabel("What does this bot do?")
                .WithDescription("A short introduction")
                .WithExpanded(true)
                .WithComponent(new TextDisplayComponentBuilder().WithContent("It lets you pick your own color role."))
        )
        .WithItem(
            new CollapsibleItemBuilder()
                .WithLabel("How do I get started?")
                .WithComponent(new TextDisplayComponentBuilder().WithContent("Run `/color` to pick a color."))
        );

    var response = new InteractionResponseBuilder()
        .WithMessageFlag(DiscordMessageFlags.IsComponentV2)
        .WithComponent(collapsible.Build())
        .Build();

    return Task.FromResult(FromSuccess(response));
}
```

A collapsible can be placed at the top level of a message or inside a container, but not inside another collapsible.
Expanding or collapsing an item happens on the user's client and does not send an interaction to your bot.

## Overflow menus

An overflow menu holds 1 to 8 groups, each with an optional label and 1 to 8 menu action items. A menu can have at most
8 items across all its groups.

A menu action item needs a label and one of these styles:

| Style                                  | Needs       | Sends an interaction |
|----------------------------------------|-------------|----------------------|
| `DiscordMenuActionItemStyle.Default`   | a custom id | Yes                  |
| `DiscordMenuActionItemStyle.Danger`    | a custom id | Yes                  |
| `DiscordMenuActionItemStyle.Link`      | a url       | No                   |

When no style is set, Discord uses `Default`.

Place the overflow menu in an action row or as the accessory of a section. An action row can hold up to 5 buttons and
overflow menus combined, but an overflow menu can't share a row with a select menu.

```csharp
var menu = new OverflowMenuComponentBuilder()
    .WithGroup(
        new OverflowMenuGroupBuilder()
            .WithLabel("Manage")
            .WithItem(new MenuActionItemComponentBuilder().WithLabel("Edit").WithCustomId("post_action;edit"))
            .WithItem(
                new MenuActionItemComponentBuilder()
                    .WithLabel("Delete")
                    .WithDescription("This can not be undone")
                    .WithStyle(DiscordMenuActionItemStyle.Danger)
                    .WithCustomId("post_action;delete")
            )
    )
    .WithGroup(
        new OverflowMenuGroupBuilder()
            .WithItem(
                new MenuActionItemComponentBuilder()
                    .WithLabel("Open website")
                    .WithStyle(DiscordMenuActionItemStyle.Link)
                    .WithUrl("https://example.com/")
            )
    );

var section = new SectionComponentBuilder()
    .WithSubComponent(new TextDisplayComponentBuilder().WithContent("# Release notes"))
    .WithAccessory(menu);
```

## Handling menu action item clicks

A click on a menu action item is handled like a button click. Add a method with `[Component]` to a class that extends
`ComponentInteractionModule`, and pass `DiscordComponentType.MenuActionItem` as the type. Arguments after a `;` in the
custom id are available in `Context.Args`, so one handler can serve several items:

```csharp
public class PostActionComponents : ComponentInteractionModule
{
    [Component("post_action", DiscordComponentType.MenuActionItem)]
    public Task<Result<IDiscordInteractionResponse>> PostActionAsync()
    {
        var action = Context.Args.FirstOrDefault(); // "edit" or "delete"

        var response = new InteractionResponseBuilder()
            .WithContent($"You picked the `{action}` action.")
            .MakePrivate()
            .Build();

        return Task.FromResult(FromSuccess(response));
    }
}
```

The type in `[Component]` must match the clicked component: a handler registered for
`DiscordComponentType.MenuActionItem` is not called for a button with the same custom id.
