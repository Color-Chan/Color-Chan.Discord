using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;

[SlashCommandGroup(
    "all",
    "All settings.",
    DefaultMemberPermissions = DiscordPermission.BanMembers,
    Contexts = [DiscordInteractionContextType.Guild],
    IntegrationTypes = [DiscordApplicationIntegrationType.UserInstall],
    IsNsfw = true
)]
public class CommandGroupSettingsModule : SlashCommandModule
{
    [SlashCommand("sub", "A sub command.")]
    public Task<Result<IDiscordInteractionResponse>> CommandAsync()
    {
        return Task.FromResult(FromSuccess("test"));
    }
}