using System.Threading.Tasks;
using Color_Chan.Discord.Commands.InteractionHandlers;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Rest.Models.Interaction;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.InteractionHandlers;

[TestFixture]
public class InteractionDispatcherTests
{
    [Test]
    public async Task Should_return_null_when_no_handler_matches()
    {
        var dispatcher = new InteractionDispatcher([new PingInteractionRequestHandler()], new Mock<ILogger<InteractionDispatcher>>().Object);
        var interaction = new DiscordInteraction(new DiscordInteractionData { RequestType = DiscordInteractionRequestType.ModalSubmit });

        var response = await dispatcher.DispatchAsync(interaction);

        response.ShouldBeNull();
    }

    [Test]
    public async Task Should_dispatch_to_matching_handler()
    {
        var dispatcher = new InteractionDispatcher([new PingInteractionRequestHandler()], new Mock<ILogger<InteractionDispatcher>>().Object);
        var interaction = new DiscordInteraction(new DiscordInteractionData { RequestType = DiscordInteractionRequestType.Ping });

        var response = await dispatcher.DispatchAsync(interaction);

        response!.Response!.Type.ShouldBe(DiscordInteractionCallbackType.Pong);
    }
}