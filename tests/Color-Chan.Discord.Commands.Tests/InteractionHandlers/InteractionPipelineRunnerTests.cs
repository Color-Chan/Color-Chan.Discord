using System.Collections.Generic;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.InteractionHandlers;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Models.Interaction;
using FluentAssertions;
using NUnit.Framework;

namespace Color_Chan.Discord.Commands.Tests.InteractionHandlers;

[TestFixture]
public class InteractionPipelineRunnerTests
{
    [Test]
    public async Task Should_run_handler_without_pipelines()
    {
        var runner = new InteractionPipelineRunner([]);
        var handlerCalled = false;

        var result = await runner.RunAsync(
            new InteractionContext(),
            () =>
            {
                handlerCalled = true;
                return Task.FromResult(Result<IDiscordInteractionResponse>.FromSuccess(new DiscordInteractionResponse()));
            }
        );

        handlerCalled.Should().BeTrue();
        result.IsSuccessful.Should().BeTrue();
    }

    [Test]
    public async Task Should_run_last_registered_pipeline_outermost()
    {
        var log = new List<string>();
        var runner = new InteractionPipelineRunner([new LoggingPipeline("first", log), new LoggingPipeline("second", log)]);

        await runner.RunAsync(
            new InteractionContext(),
            () =>
            {
                log.Add("handler");
                return Task.FromResult(Result<IDiscordInteractionResponse>.FromSuccess(new DiscordInteractionResponse()));
            }
        );

        log.Should().Equal("second:before", "first:before", "handler", "first:after", "second:after");
    }

    private class LoggingPipeline(string name, List<string> log) : IInteractionPipeline
    {
        public async Task<Result<IDiscordInteractionResponse>> HandleAsync(IInteractionContext context, InteractionHandlerDelegate next)
        {
            log.Add($"{name}:before");
            var result = await next();
            log.Add($"{name}:after");
            return result;
        }
    }
}