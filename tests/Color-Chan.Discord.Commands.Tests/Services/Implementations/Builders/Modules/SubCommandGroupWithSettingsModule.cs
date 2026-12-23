using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;

[SlashCommandGroup("group", "A group.")]
public class SubCommandGroupWithSettingsModule : SlashCommandModule
{
    [SlashCommandGroup("subgroup", "A sub command group.", IsNsfw = true)]
    [SlashCommand("sub", "A sub command.")]
    public Task<Result<IDiscordInteractionResponse>> CommandAsync()
    {
        return Task.FromResult(FromSuccess("test"));
    }
}