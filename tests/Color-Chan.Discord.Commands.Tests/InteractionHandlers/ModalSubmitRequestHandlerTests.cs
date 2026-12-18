using System;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.Exceptions;
using Color_Chan.Discord.Commands.InteractionHandlers;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Models.Interaction;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Language.Flow;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.InteractionHandlers;

[TestFixture]
public class ModalSubmitRequestHandlerTests
{
    [SetUp]
    public void SetUp()
    {
        _modalInfoMock = new Mock<IModalInfo>();
        _modalServiceMock = new Mock<IModalService>();
        _modalServiceMock.Setup(x => x.SearchModal("feedback")).Returns(_modalInfoMock.Object);
        _restApplicationMock = new Mock<IDiscordRestApplication>();
    }

    private Mock<IModalInfo> _modalInfoMock = null!;
    private Mock<IModalService> _modalServiceMock = null!;
    private Mock<IDiscordRestApplication> _restApplicationMock = null!;

    [Test]
    public void Should_only_handle_modal_submit_interactions()
    {
        // Arrange
        var handler = CreateHandler();

        // Act
        var canHandle = handler.CanHandle(CreateInteraction("feedback"));

        // Assert
        canHandle.ShouldBeTrue();
        handler.CanHandle(new DiscordInteraction(new DiscordInteractionData { RequestType = DiscordInteractionRequestType.MessageComponent, Token = "token" })).ShouldBeFalse();
    }

    [Test]
    public async Task Should_parse_custom_id_arguments_and_pass_submitted_values()
    {
        // Arrange
        IModalContext? executedContext = null;
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(new DiscordInteractionResponse()))
            .Callback<IModalInfo, IModalContext, IServiceProvider>((_, context, _) => executedContext = context);

        // Act
        await CreateHandler().HandleInteractionAsync(CreateInteraction("feedback;first;second"));

        // Assert
        executedContext!.Args.ShouldBe(new[] { "first", "second" });
        executedContext.GetTextInputValue("feedback_text").ShouldBe("It is great");
    }

    [Test]
    public async Task Should_return_the_modal_response()
    {
        // Arrange
        var expected = new InteractionResponseBuilder().WithContent("Thanks!").Build();
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(expected));

        // Act
        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("feedback"));

        // Assert
        response.Acknowledged.ShouldBeFalse();
        response.Response.ShouldBe(expected);
    }

    [Test]
    public void Should_throw_interaction_result_exception_when_modal_is_not_found()
    {
        // Arrange
        var handler = CreateHandler();

        // Act & Assert
        Assert.ThrowsAsync<InteractionResultException>(() => handler.HandleInteractionAsync(CreateInteraction("unknown")));
    }

    [Test]
    public async Task Should_send_default_error_message_when_modal_is_not_found()
    {
        // Arrange
        var handler = CreateHandler(new ModalInteractionConfiguration { SendDefaultErrorMessage = true });

        // Act
        var response = await handler.HandleInteractionAsync(CreateInteraction("unknown"));

        // Assert
        response.Acknowledged.ShouldBeFalse();
        response.Response!.Type.ShouldBe(DiscordInteractionCallbackType.ChannelMessageWithSource);
        _modalServiceMock.Verify(x => x.ExecuteModalInteractionAsync(It.IsAny<IModalInfo>(), It.IsAny<IModalContext>(), It.IsAny<IServiceProvider>()), Times.Never);
    }

    [Test]
    public void Should_fail_when_modal_returns_another_modal()
    {
        // Arrange
        var modal = new ModalBuilder()
            .WithCustomId("other")
            .WithTitle("Other")
            .WithComponent(new TextDisplayComponentBuilder().WithContent("text").Build())
            .Build();
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(modal));
        var handler = CreateHandler();

        // Act & Assert
        Assert.ThrowsAsync<InteractionResultException>(() => handler.HandleInteractionAsync(CreateInteraction("feedback")));
    }

    [Test]
    public async Task Should_return_deferred_update_when_modal_from_component_returns_no_response()
    {
        // Arrange
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(null!));

        // Act
        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("feedback", true));

        // Assert
        response.Acknowledged.ShouldBeFalse();
        response.Response!.Type.ShouldBe(DiscordInteractionCallbackType.DeferredUpdateMessage);
    }

    [Test]
    public void Should_throw_when_modal_from_slash_command_returns_no_response()
    {
        // Arrange
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(null!));
        var handler = CreateHandler();

        // Act & Assert
        Assert.ThrowsAsync<InteractionResultException>(() => handler.HandleInteractionAsync(CreateInteraction("feedback")));
    }

    [Test]
    public async Task Should_defer_ephemerally_with_channel_message()
    {
        // Arrange
        _modalInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.ChannelMessage, true));
        SetUpAcknowledge();
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(new DiscordInteractionResponse()));

        // Act
        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("feedback"));

        // Assert
        response.Acknowledged.ShouldBeTrue();
        _restApplicationMock.Verify(
            x => x.CreateInteractionResponseAsync(
                It.IsAny<ulong>(),
                It.IsAny<string>(),
                It.Is<DiscordInteractionResponseData>(data => data.Type == DiscordInteractionCallbackType.DeferredChannelMessageWithSource && data.Data!.Flags == DiscordMessageFlags.Ephemeral)
            ),
            Times.Once
        );
    }

    [Test]
    public async Task Should_return_nothing_when_update_deferred_modal_returns_no_response()
    {
        // Arrange
        _modalInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.UpdateMessage));
        SetUpAcknowledge();
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(null!));

        // Act
        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("feedback", true));

        // Assert
        response.Acknowledged.ShouldBeTrue();
        response.Response.ShouldBeNull();
    }

    [Test]
    public async Task Should_not_defer_update_when_modal_is_not_opened_from_a_message()
    {
        // Arrange
        _modalInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.UpdateMessage));
        var expected = new InteractionResponseBuilder().WithContent("Thanks!").Build();
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(expected));

        // Act
        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("feedback"));

        // Assert
        response.Acknowledged.ShouldBeFalse();
        response.Response.ShouldBe(expected);
        _restApplicationMock.Verify(x => x.CreateInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordInteractionResponseData>()), Times.Never);
    }

    [Test]
    public async Task Should_fail_when_modal_not_opened_from_a_message_returns_update_response()
    {
        // Arrange
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(new DiscordInteractionResponse { Type = DiscordInteractionCallbackType.UpdateMessage }));
        var handler = CreateHandler(new ModalInteractionConfiguration { SendDefaultErrorMessage = true });

        // Act
        var response = await handler.HandleInteractionAsync(CreateInteraction("feedback"));

        // Assert
        response.Acknowledged.ShouldBeFalse();
        response.Response!.Type.ShouldBe(DiscordInteractionCallbackType.ChannelMessageWithSource);
    }

    [Test]
    public async Task Should_send_default_error_message_when_channel_message_defer_returns_no_response()
    {
        // Arrange
        _modalInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.ChannelMessage));
        SetUpAcknowledge();
        SetUpResult(Result<IDiscordInteractionResponse>.FromSuccess(null!));
        var handler = CreateHandler(new ModalInteractionConfiguration { SendDefaultErrorMessage = true });

        // Act
        var response = await handler.HandleInteractionAsync(CreateInteraction("feedback"));

        // Assert
        response.Acknowledged.ShouldBeTrue();
        response.Response.ShouldNotBeNull();
    }

    private IReturnsResult<IModalService> SetUpResult(Result<IDiscordInteractionResponse> result)
    {
        return _modalServiceMock
            .Setup(x => x.ExecuteModalInteractionAsync(It.IsAny<IModalInfo>(), It.IsAny<IModalContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(result);
    }

    private void SetUpAcknowledge()
    {
        _restApplicationMock
            .Setup(x => x.CreateInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordInteractionResponseData>()))
            .ReturnsAsync(Result.FromSuccess());
    }

    private ModalSubmitRequestHandler CreateHandler(ModalInteractionConfiguration? configuration = null)
    {
        var serviceProvider = new ServiceCollection().BuildServiceProvider();
        var services = new InteractionHandlerServices(
            new InteractionContextFactory(new Mock<IDiscordRestGuild>().Object, new Mock<IDiscordRestChannel>().Object),
            new InteractionAcknowledger(_restApplicationMock.Object, new Mock<ILogger<InteractionAcknowledger>>().Object),
            new InteractionPipelineRunner([]),
            serviceProvider
        );

        return new ModalSubmitRequestHandler(
            new Mock<ILogger<ModalSubmitRequestHandler>>().Object,
            new OptionsWrapper<ModalInteractionConfiguration>(configuration ?? new ModalInteractionConfiguration()),
            _modalServiceMock.Object,
            services
        );
    }

    private static DiscordInteraction CreateInteraction(string customId, bool fromComponent = false)
    {
        return new DiscordInteraction(
            new DiscordInteractionData
            {
                RequestType = DiscordInteractionRequestType.ModalSubmit,
                Data = new DiscordInteractionRequestData
                {
                    CustomId = customId,
                    Components =
                    [
                        new DiscordComponentData
                        {
                            Type = DiscordComponentType.Label,
                            Component = new DiscordComponentData { Type = DiscordComponentType.TextInput, CustomId = "feedback_text", Value = DiscordComponentValue.FromString("It is great") }
                        }
                    ]
                },
                Message = fromComponent ? new DiscordMessageData { Id = 4, Author = new DiscordUserData { Id = 2 } } : null,
                User = new DiscordUserData { Id = 1 },
                ApplicationId = 2,
                ChannelId = 3,
                Token = "token"
            }
        );
    }
}