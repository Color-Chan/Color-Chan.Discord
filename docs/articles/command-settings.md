# Command settings

`[SlashCommand]` and `[SlashCommandGroup]` have settings that decide who can see a command and where:

```csharp
[SlashCommand(
    "ban",
    "Bans a member.",
    DefaultMemberPermissions = DiscordPermission.BanMembers,
    Contexts = [DiscordInteractionContextType.Guild],
    IntegrationTypes = [DiscordApplicationIntegrationType.GuildInstall]
)]
```

| Setting                    | What it does                                      | When it is not set                       |
|----------------------------|---------------------------------------------------|------------------------------------------|
| `DefaultMemberPermissions` | The permissions a member needs to use the command | Everyone can use it                      |
| `Contexts`                 | Guilds, DMs with your bot, or other DMs           | Discord decides                          |
| `IntegrationTypes`         | Guild installs, user installs, or both            | The install types of your app            |
| `IsNsfw`                   | Makes the command age-restricted                  | The command is not age-restricted        |

The enums live in `Color_Chan.Discord.Core.Common.API.DataModels` and its `Interaction` and `Application` namespaces.

## Permissions

Set `DefaultMemberPermissions` to `DiscordPermission.None` to only let administrators use the command.

Discord only checks these permissions in guilds. In a DM with your bot, everyone can use the command. Set `Contexts` to
`[DiscordInteractionContextType.Guild]` to prevent that.

Guilds can change who can use a command in their server settings. Add `[RequireUserPermission]` as well when your bot
always has to check the permission.

## Sub commands

Discord only supports these settings on the whole command. Set them on the class with `[SlashCommandGroup]`. Loading the
commands fails with an `InvalidSlashCommandSettingsException` when a sub command or a sub command group has its own.
The same happens for a method with `[SlashCommandGroup]` settings in a class that isn't a command group.

## Guild commands

`Contexts` and `IntegrationTypes` only work for global commands. They are ignored, with a warning in the logs, for
commands with `[SlashCommandGuild]`.

## Auto sync

Auto sync updates the command when a setting changes, and resets it when you remove it from the attribute.
`IntegrationTypes` is the exception: the old value stays on Discord until you set another one.

## Where an interaction came from

The context of an interaction tells you more about where it was used:

```csharp
var isBotDm = Context.ContextType == DiscordInteractionContextType.BotDm;
var userLanguage = Context.Locale;       // for example "en-US"
var guildLanguage = Context.GuildLocale; // null in DMs
var installedByUser = Context.AuthorizingIntegrationOwners?.UserId;
```
