using System;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.InteractionHandlers;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Core;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using Color_Chan.Discord.Core.Common.API.Params.Webhook;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models.Message;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Models.Interaction;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.InteractionHandlers;

[TestFixture]
public class InteractionResponseSenderTests
{
    [SetUp]
    public void SetUp()
    {
        _restApplicationMock = new Mock<IDiscordRestApplication>();
        _restApplicationMock
            .Setup(x => x.EditOriginalInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordEditWebhookMessage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IDiscordMessage>.FromSuccess(new Mock<IDiscordMessage>().Object));
        _loggerMock = new Mock<ILogger<InteractionResponseSender>>();
        _sender = new InteractionResponseSender(_restApplicationMock.Object, new DiscordTokens("bot", "public", 42), _loggerMock.Object);
    }

    private Mock<ILogger<InteractionResponseSender>> _loggerMock = null!;
    private Mock<IDiscordRestApplication> _restApplicationMock = null!;
    private InteractionResponseSender _sender = null!;

    private static readonly DiscordInteraction Interaction = new(
        new DiscordInteractionData
        {
            Id = 1,
            Token = "token",
            User = new DiscordUserData { Id = 1 }
        }
    );

    [Test]
    public async Task Should_return_response_body_when_not_acknowledged()
    {
        var response = new InternalInteractionResponse(false, new DiscordInteractionResponse { Type = DiscordInteractionCallbackType.Modal });

        var result = await _sender.SendAsync(Interaction, response);

        result.IsSuccessful.ShouldBeTrue();
        result.Entity!.Type.ShouldBe(DiscordInteractionCallbackType.Modal);
        VerifyEdited(Times.Never());
    }

    [Test]
    public async Task Should_edit_original_response_when_acknowledged()
    {
        var response = new InternalInteractionResponse(
            true,
            new DiscordInteractionResponse
            {
                Type = DiscordInteractionCallbackType.ChannelMessageWithSource,
                Data = new DiscordInteractionCallback { Content = "done" }
            }
        );

        var result = await _sender.SendAsync(Interaction, response);

        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldBeNull();
        _restApplicationMock.Verify(
            x => x.EditOriginalInteractionResponseAsync(
                42,
                "token",
                It.Is<DiscordEditWebhookMessage>(message => message.Content == "done"),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }

    [TestCase(DiscordInteractionCallbackType.Modal)]
    [TestCase(DiscordInteractionCallbackType.ApplicationCommandAutocompleteResult)]
    public async Task Should_reject_first_only_response_when_acknowledged(DiscordInteractionCallbackType type)
    {
        var response = new InternalInteractionResponse(true, new DiscordInteractionResponse { Type = type });

        var result = await _sender.SendAsync(Interaction, response);

        result.IsSuccessful.ShouldBeFalse();
        VerifyEdited(Times.Never());
    }

    [Test]
    public async Task Should_not_clear_content_and_embeds_when_response_does_not_have_them()
    {
        // Arrange
        var response = new InternalInteractionResponse(
            true,
            new DiscordInteractionResponse
            {
                Type = DiscordInteractionCallbackType.ChannelMessageWithSource,
                Data = new DiscordInteractionCallback()
            }
        );

        // Act
        await _sender.SendAsync(Interaction, response);

        // Assert
        _restApplicationMock.Verify(
            x => x.EditOriginalInteractionResponseAsync(
                42,
                "token",
                It.Is<DiscordEditWebhookMessage>(message => !message.Content.HasValue && !message.Embeds.HasValue),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }

    [Test]
    public async Task Should_send_nothing_when_acknowledged_without_response()
    {
        var result = await _sender.SendAsync(Interaction, new InternalInteractionResponse(true, null));

        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldBeNull();
        VerifyEdited(Times.Never());
    }

    [Test]
    public async Task Should_fail_when_not_acknowledged_without_response()
    {
        var result = await _sender.SendAsync(Interaction, new InternalInteractionResponse(false, null));

        result.IsSuccessful.ShouldBeFalse();
    }

    [Test]
    public async Task Should_send_nothing_when_acknowledged_response_has_no_data()
    {
        // Arrange
        var response = new InternalInteractionResponse(true, new DiscordInteractionResponse { Type = DiscordInteractionCallbackType.DeferredUpdateMessage });

        // Act
        var result = await _sender.SendAsync(Interaction, response);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldBeNull();
        VerifyEdited(Times.Never());
    }

    private void VerifyEdited(Times times)
    {
        _restApplicationMock.Verify(x => x.EditOriginalInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordEditWebhookMessage>(), It.IsAny<CancellationToken>()), times);
    }

    [Test]
    public async Task Should_warn_when_ephemeral_response_follows_public_defer()
    {
        // Arrange
        var response = CreateEphemeralResponse(new InteractionDeferSettings(InteractionDeferMode.ChannelMessage));

        // Act
        var result = await _sender.SendAsync(Interaction, response);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        VerifyWarned(Times.Once());
        VerifyEdited(Times.Once());
    }

    [TestCase(InteractionDeferMode.ChannelMessage, true)]
    [TestCase(InteractionDeferMode.UpdateMessage, false)]
    public async Task Should_not_warn_when_ephemeral_flag_matches_defer(InteractionDeferMode mode, bool ephemeral)
    {
        // Arrange
        var response = CreateEphemeralResponse(new InteractionDeferSettings(mode, ephemeral));

        // Act
        await _sender.SendAsync(Interaction, response);

        // Assert
        VerifyWarned(Times.Never());
    }

    private static InternalInteractionResponse CreateEphemeralResponse(InteractionDeferSettings defer)
    {
        return new InternalInteractionResponse(
            true,
            new DiscordInteractionResponse
            {
                Type = DiscordInteractionCallbackType.ChannelMessageWithSource,
                Data = new DiscordInteractionCallback { Content = "secret", Flags = DiscordMessageFlags.Ephemeral }
            }
        )
        {
            Defer = defer
        };
    }

    private void VerifyWarned(Times times)
    {
        _loggerMock.Verify(
            x => x.Log(LogLevel.Warning, It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), It.IsAny<Exception?>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            times
        );
    }
}