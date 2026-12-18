using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.InteractionHandlers;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Guild;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Models.Interaction;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.InteractionHandlers;

[TestFixture]
public class InteractionContextFactoryTests
{
    [Test]
    public async Task Should_load_guild_and_channel_at_the_same_time()
    {
        // Each REST call only completes once both calls have started.
        var bothStarted = new TaskCompletionSource();
        var started = 0;
        var guild = new Mock<IDiscordGuild>().Object;
        var channel = new Mock<IDiscordChannel>().Object;

        var restGuildMock = new Mock<IDiscordRestGuild>();
        restGuildMock
            .Setup(x => x.GetGuildAsync(10, true, It.IsAny<CancellationToken>()))
            .Returns(async () =>
                {
                    MarkStarted();
                    await bothStarted.Task;
                    return Result<IDiscordGuild>.FromSuccess(guild);
                }
            );

        var restChannelMock = new Mock<IDiscordRestChannel>();
        restChannelMock
            .Setup(x => x.GetChannelAsync(20, It.IsAny<CancellationToken>()))
            .Returns(async () =>
                {
                    MarkStarted();
                    await bothStarted.Task;
                    return Result<IDiscordChannel>.FromSuccess(channel);
                }
            );

        var factory = new InteractionContextFactory(restGuildMock.Object, restChannelMock.Object);
        var configuration = new SlashCommandConfiguration { EnableAutoGetGuild = true, EnableAutoGetChannel = true };
        var interaction = new DiscordInteraction(
            new DiscordInteractionData
            {
                Data = new DiscordInteractionRequestData(),
                User = new DiscordUserData { Id = 1 },
                GuildId = 10,
                ChannelId = 20,
                Token = "token"
            }
        );

        var createTask = factory.CreateAsync(interaction, configuration);
        var finished = await Task.WhenAny(createTask, Task.Delay(5000));

        finished.ShouldBe(createTask, "the guild and channel requests should run at the same time");
        var context = await createTask;
        context.Guild.ShouldBeSameAs(guild);
        context.Channel.ShouldBeSameAs(channel);

        void MarkStarted()
        {
            if (Interlocked.Increment(ref started) == 2)
            {
                bothStarted.SetResult();
            }
        }
    }
}