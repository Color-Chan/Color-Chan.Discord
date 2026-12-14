#pragma warning disable 1998
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Models.Interaction;

namespace Color_Chan.Discord.Commands.Tests.Valid2;

public class ValidMockModalModule : ModalInteractionModule
{
    [Modal("modal1")]
    public async Task<Result<IDiscordInteractionResponse>> Modal1Async()
    {
        return FromSuccess(
            new DiscordInteractionResponse
            {
                Type = DiscordInteractionCallbackType.ChannelMessageWithSource
            }
        );
    }

    [Modal("modal2", Defer = InteractionDeferMode.ChannelMessage, Ephemeral = true)]
    public async Task<Result<IDiscordInteractionResponse>> Modal2Async()
    {
        return FromSuccess(
            new DiscordInteractionResponse
            {
                Type = DiscordInteractionCallbackType.ChannelMessageWithSource
            }
        );
    }
}