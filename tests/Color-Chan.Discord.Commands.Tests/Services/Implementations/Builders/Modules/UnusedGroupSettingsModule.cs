using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;

public class UnusedGroupSettingsModule : SlashCommandModule
{
    [SlashCommandGroup("admin", "A group on a module that is not a group.", DefaultMemberPermissions = DiscordPermission.BanMembers)]
    [SlashCommand("purge", "A command.")]
    public Task<Result<IDiscordInteractionResponse>> CommandAsync()
    {
        return Task.FromResult(FromSuccess("test"));
    }
}
