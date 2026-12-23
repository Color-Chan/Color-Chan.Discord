using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;

public class CommandSettingsModule : SlashCommandModule
{
    [SlashCommand(
        "all",
        "All settings.",
        DefaultMemberPermissions = DiscordPermission.BanMembers,
        Contexts = [DiscordInteractionContextType.Guild],
        IntegrationTypes = [DiscordApplicationIntegrationType.UserInstall],
        IsNsfw = true
    )]
    public Task<Result<IDiscordInteractionResponse>> CommandAsync()
    {
        return Task.FromResult(FromSuccess("test"));
    }

    [SlashCommand("none", "No settings.")]
    public Task<Result<IDiscordInteractionResponse>> NoSettingsAsync()
    {
        return Task.FromResult(FromSuccess("test"));
    }

    [SlashCommand("admin", "Only for administrators.", DefaultMemberPermissions = DiscordPermission.None)]
    public Task<Result<IDiscordInteractionResponse>> AdministratorAsync()
    {
        return Task.FromResult(FromSuccess("test"));
    }
}