# Modals

A modal is a pop-up form. A slash command or a component can open one, and when the user submits it, your bot receives
a modal submit interaction with the values they entered.

The modal types live in these namespaces:

- `Color_Chan.Discord.Commands.MessageBuilders`: `ModalBuilder`
- `Color_Chan.Discord.Commands.MessageBuilders.Components`: `LabelComponentBuilder`, `TextInputComponentBuilder`,
  `ColorPickerComponentBuilder`, `StringSelectComponentBuilder`, `SelectOptionBuilder`, `UserSelectComponentBuilder`,
  `RoleSelectComponentBuilder`, `RadioGroupComponentBuilder`, `CheckboxGroupComponentBuilder`, `GroupOptionBuilder`,
  `CheckboxComponentBuilder`, `TextDisplayComponentBuilder`
- `Color_Chan.Discord.Commands.Attributes`: `ModalAttribute`
- `Color_Chan.Discord.Commands.Modules`: `ModalInteractionModule`

## Opening a modal

Return the modal from a slash command or a component. A modal holds 1 to 5 top-level components: labels with an input
component, and text displays.

```csharp
public class FeedbackCommands : SlashCommandModule
{
    [SlashCommand("feedback", "Give feedback.")]
    public Task<Result<IDiscordInteractionResponse>> FeedbackAsync()
    {
        var textInput = new TextInputComponentBuilder()
                        .WithCustomId("feedback_text")
                        .WithStyle(DiscordTextInputStyle.Paragraph)
                        .WithPlaceholder("Tell us what you think...")
                        .WithMaxLength(1000)
                        .Build();

        var modal = new ModalBuilder()
                    .WithCustomId("feedback")
                    .WithTitle("Feedback")
                    .WithComponent(new TextDisplayComponentBuilder().WithContent("Thanks for your time!").Build())
                    .WithComponent(new LabelComponentBuilder().WithLabel("Your feedback").WithComponent(textInput).Build())
                    .Build();

        return Task.FromResult(FromSuccess(modal));
    }
}
```

A modal must be the first response to an interaction. Do not set `Defer` on a slash command or component that opens a
modal. If the interaction was already deferred, the modal is not sent and an error is logged.

## Handling the submitted modal

Add a method with `[Modal("custom_id")]` to a class that extends `ModalInteractionModule`. The custom id must match the
custom id of the modal. Read the values with `Context.GetTextInputValue`, using the custom id of the text input:

```csharp
public class FeedbackModals : ModalInteractionModule
{
    [Modal("feedback")]
    public Task<Result<IDiscordInteractionResponse>> FeedbackAsync()
    {
        var feedback = Context.GetTextInputValue("feedback_text");

        var response = new InteractionResponseBuilder()
                       .WithContent($"Thanks for your feedback: {feedback}")
                       .MakePrivate()
                       .Build();

        return Task.FromResult(FromSuccess(response));
    }
}
```

`GetTextInputValue` returns an empty string when an optional text input was left empty, and `null` when the modal has
no text input with that custom id. The full submitted component tree is available in `Context.Data.Components`.

Modal handlers are registered by `RegisterSlashCommandsAsync`, together with your slash commands and components. Two
modal handlers can not use the same custom id.

A modal submit can not be answered with another modal. Returning one is handled as a failed interaction.

## Color picker

A color picker lets the user pick a color. Like a text input, it goes inside a label. `WithDefaultColor` pre-selects a
color, for example the current color of a role. Discord does not support transparency, so the alpha channel is ignored.

```csharp
var colorPicker = new ColorPickerComponentBuilder()
                  .WithCustomId("role_color")
                  .WithDefaultColor(role.Color)
                  .Build();

var modal = new ModalBuilder()
            .WithCustomId($"recolor;{role.Id}")
            .WithTitle("Change role color")
            .WithComponent(new LabelComponentBuilder().WithLabel("New color").WithComponent(colorPicker).Build())
            .Build();
```

Read the picked color with `Context.GetColorPickerValue`. It returns a `System.Drawing.Color`, so you can pass it
straight to a role update:

```csharp
[Modal("recolor")]
public async Task<Result<IDiscordInteractionResponse>> RecolorAsync()
{
    var color = Context.GetColorPickerValue("role_color");
    // ...
}
```

`GetColorPickerValue` returns `null` when an optional color picker (`WithRequired(false)`) was left empty, and when
the modal has no color picker with that custom id.

See the `samples/ColorPicker` project for a full example that changes the color of a role.

## Selects

String, user and role selects go inside a label, like a text input. Set how many values the user must pick with
`WithMinValues` and `WithMaxValues`. Both default to 1.

```csharp
var size = new StringSelectComponentBuilder()
           .WithCustomId("size")
           .WithPlaceholder("Pick a size")
           .AddOption(new SelectOptionBuilder().WithLabel("Small").WithValue("small"))
           .AddOption(new SelectOptionBuilder().WithLabel("Large").WithValue("large").WithDefault(true))
           .Build();

var roles = new RoleSelectComponentBuilder()
            .WithCustomId("roles")
            .WithMaxValues(3)
            .AddDefaultRole(roleId)
            .Build();

var users = new UserSelectComponentBuilder()
            .WithCustomId("reviewers")
            .WithMinValues(0)
            .WithRequired(false)
            .Build();
```

`AddDefaultRole` and `AddDefaultUser` pre-select a role or user. The number of defaults must be within the minimum and
maximum number of values. In a modal, `WithMinValues(0)` also needs `WithRequired(false)`, because Discord makes a
component in a modal required by default.

Read the selected values in the modal handler:

```csharp
IReadOnlyList<string>? sizes = Context.GetStringSelectValues("size");     // the option values
IReadOnlyList<ulong>? roleIds = Context.GetRoleSelectValues("roles");     // the role IDs
IReadOnlyList<ulong>? userIds = Context.GetUserSelectValues("reviewers"); // the user IDs
```

Each getter returns an empty list when an optional select was left empty, and `null` when the modal has no component
with that custom id. Discord also sends the selected users, members and roles in `Context.Data.Resolved`.

The same select builders also work in a message. Put the select in an `ActionRowComponentBuilder` (one select per
row) and handle it with a `[Component]` method. There the picked values are in `Context.Data.Values`, and the resolved
users and roles in `Context.Data.Resolved`. `WithDisabled` only works in a message, and `WithRequired` only in a
modal.

## Radio groups and checkboxes

These components can only be used in a modal, inside a label.

- A **radio group** lets the user pick one option from 2 to 10 options.
- A **checkbox group** lets the user check any number of 1 to 10 options. Limit it with `WithMinValues` and
  `WithMaxValues`.
- A **checkbox** is a single checkbox. It can not be required. To make the user check a box, use a checkbox group with
  one option.

Both groups take their options from `GroupOptionBuilder`. A group option has a value, a label, an optional description
and can be checked by default. It has no emoji.

```csharp
var plan = new RadioGroupComponentBuilder()
           .WithCustomId("plan")
           .AddOption(new GroupOptionBuilder().WithLabel("Monthly").WithValue("monthly").WithDefault(true))
           .AddOption(new GroupOptionBuilder().WithLabel("Yearly").WithValue("yearly").WithDescription("Save 20%"))
           .Build();

var topics = new CheckboxGroupComponentBuilder()
             .WithCustomId("topics")
             .AddOption(new GroupOptionBuilder().WithLabel("Releases").WithValue("releases"))
             .AddOption(new GroupOptionBuilder().WithLabel("Events").WithValue("events"))
             .WithMinValues(0)
             .WithRequired(false)
             .Build();

var newsletter = new CheckboxComponentBuilder()
                 .WithCustomId("newsletter")
                 .WithDefault(true)
                 .Build();
```

Read them in the modal handler:

```csharp
string? plan = Context.GetRadioGroupValue("plan");                        // the picked option value
IReadOnlyList<string>? topics = Context.GetCheckboxGroupValues("topics"); // the checked option values
bool? newsletter = Context.GetCheckboxValue("newsletter");                // whether the box is checked
```

`GetRadioGroupValue` returns `null` when an optional radio group was left empty. `GetCheckboxGroupValues` returns an
empty list when nothing was checked. All three return `null` when the modal has no component with that custom id.

## Custom id arguments

As with components, you can add arguments to the custom id of a modal. They are split off with `;` and added to
`Context.Args`:

```csharp
new ModalBuilder().WithCustomId($"rename;{roleId}") // opens the modal

[Modal("rename")]
public Task<Result<IDiscordInteractionResponse>> RenameAsync()
{
    var roleId = ulong.Parse(Context.Args[0]);
    // ...
}
```

Change the separator with `ModalInteractionConfiguration.CustomIdDataSeparator`. Keep the custom id, including its
arguments, within 100 characters.

## Deferring

`[Modal]` takes the same `Defer` and `Ephemeral` options as `[Component]`:

- `InteractionDeferMode.ChannelMessage` shows a loading message. Your method must then return a response.
- `InteractionDeferMode.UpdateMessage` only works when the modal was opened from a component. It updates the message
  that has the component. For a modal opened from a slash command the interaction is not deferred and a warning is
  logged. Returning an update response from such a modal is handled as a failure.

When a modal opened from a component returns no response, the interaction is acknowledged without changing the message.
When a modal opened from a slash command returns no response, the interaction is handled as a failure.

## Configuration

`ModalInteractionConfiguration` has the same `SendDefaultErrorMessage`, `EnableAutoGetGuild` and `EnableAutoGetChannel`
options as the other interaction configurations, plus `CustomIdDataSeparator`. Set it with
`ColorChanConfigurations.ModalInteractionConfig`:

```csharp
var config = new ColorChanConfigurations
{
    ModalInteractionConfig = modalOptions => { modalOptions.SendDefaultErrorMessage = true; }
};
```

## Action rows

Discord has deprecated text inputs in action rows in favour of labels. Use `LabelComponentBuilder` for new modals.
`GetTextInputValue` still finds text inputs inside action rows, so older modals keep working.

See the `samples/Modals` project for a full example, including a button that opens a modal, a `/survey modal` command
that uses every component on this page, and a user select in a message.
