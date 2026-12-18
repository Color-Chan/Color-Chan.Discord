# Modals

A modal is a pop-up form. A slash command or a component can open one, and when the user submits it, your bot receives
a modal submit interaction with the values they entered.

The modal types live in these namespaces:

- `Color_Chan.Discord.Commands.MessageBuilders`: `ModalBuilder`
- `Color_Chan.Discord.Commands.MessageBuilders.Components`: `LabelComponentBuilder`, `TextInputComponentBuilder`,
  `TextDisplayComponentBuilder`
- `Color_Chan.Discord.Commands.Attributes`: `ModalAttribute`
- `Color_Chan.Discord.Commands.Modules`: `ModalInteractionModule`

## Opening a modal

Return the modal from a slash command or a component. A modal holds 1 to 5 top-level components: labels with a text
input, and text displays.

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

See the `samples/Modals` project for a full example, including a button that opens a modal.
