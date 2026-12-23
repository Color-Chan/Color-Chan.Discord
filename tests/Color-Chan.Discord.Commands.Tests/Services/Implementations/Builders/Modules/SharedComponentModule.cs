using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;

public abstract class SharedComponentModule : ComponentInteractionModule
{
    [Component("purge", DiscordComponentType.Button)]
    public Task<Result<IDiscordInteractionResponse>> PurgeAsync()
    {
        return Task.FromResult(FromSuccess(GetType().Name));
    }
}