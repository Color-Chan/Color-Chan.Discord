using System;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.Exceptions;
using Color_Chan.Discord.Commands.InteractionHandlers;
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
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace Color_Chan.Discord.Commands.Tests.InteractionHandlers;

[TestFixture]
public class MessageComponentRequestHandlerTests
{
    [SetUp]
    public void SetUp()
    {
        _componentInfoMock = new Mock<IComponentInfo>();
        _componentServiceMock = new Mock<IComponentService>();
        _componentServiceMock.Setup(x => x.SearchComponent("button")).Returns(_componentInfoMock.Object);
        _restApplicationMock = new Mock<IDiscordRestApplication>();
    }

    private Mock<IComponentInfo> _componentInfoMock = null!;
    private Mock<IComponentService> _componentServiceMock = null!;
    private Mock<IDiscordRestApplication> _restApplicationMock = null!;

    [Test]
    public async Task Should_parse_custom_id_arguments()
    {
        IComponentContext? executedContext = null;
        _componentServiceMock
            .Setup(x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()))
            .Callback<IComponentInfo, IComponentContext, IServiceProvider>((_, context, _) => executedContext = context)
            .ReturnsAsync(Result<IDiscordInteractionResponse>.FromSuccess(new DiscordInteractionResponse()));

        await CreateHandler().HandleInteractionAsync(CreateInteraction("button;first;second"));

        executedContext!.Args.Should().Equal("first", "second");
    }

    [Test]
    public async Task Should_send_default_error_message_when_component_is_not_found()
    {
        // Arrange
        var handler = CreateHandler(new ComponentInteractionConfiguration { SendDefaultErrorMessage = true });

        // Act
        var response = await handler.HandleInteractionAsync(CreateInteraction("unknown"));

        // Assert
        response.Acknowledged.Should().BeFalse();
        response.Response.Should().NotBeNull();
        _componentServiceMock.Verify(
            x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()),
            Times.Never
        );
    }

    [Test]
    public void Should_throw_interaction_result_exception_when_component_is_not_found()
    {
        // Arrange
        var handler = CreateHandler();

        // Act & Assert
        Assert.ThrowsAsync<InteractionResultException>(() => handler.HandleInteractionAsync(CreateInteraction("unknown")));
    }

    [Test]
    public async Task Should_return_deferred_update_when_component_returns_no_response()
    {
        _componentServiceMock
            .Setup(x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result<IDiscordInteractionResponse>.FromSuccess(null!));

        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("button"));

        response.Acknowledged.Should().BeFalse();
        response.Response!.Type.Should().Be(DiscordInteractionCallbackType.DeferredUpdateMessage);
    }

    [Test]
    public async Task Should_defer_with_channel_message_when_defer_mode_is_channel_message()
    {
        // Arrange
        _componentInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.ChannelMessage));
        _restApplicationMock
            .Setup(x => x.CreateInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordInteractionResponseData>()))
            .ReturnsAsync(Result.FromSuccess());
        _componentServiceMock
            .Setup(x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result<IDiscordInteractionResponse>.FromSuccess(new DiscordInteractionResponse()));

        // Act
        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("button"));

        // Assert
        response.Acknowledged.Should().BeTrue();
        _restApplicationMock.Verify(
            x => x.CreateInteractionResponseAsync(
                It.IsAny<ulong>(),
                It.IsAny<string>(),
                It.Is<DiscordInteractionResponseData>(data => data.Type == DiscordInteractionCallbackType.DeferredChannelMessageWithSource)
            ),
            Times.Once
        );
    }

    [Test]
    public async Task Should_not_defer_when_defer_mode_is_none()
    {
        // Arrange
        _componentInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.None));
        _componentServiceMock
            .Setup(x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result<IDiscordInteractionResponse>.FromSuccess(new DiscordInteractionResponse()));

        // Act
        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("button"));

        // Assert
        response.Acknowledged.Should().BeFalse();
        _restApplicationMock.Verify(x => x.CreateInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordInteractionResponseData>()), Times.Never);
    }

    [Test]
    public async Task Should_defer_ephemerally_when_ephemeral()
    {
        // Arrange
        _componentInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.ChannelMessage, true));
        _restApplicationMock
            .Setup(x => x.CreateInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordInteractionResponseData>()))
            .ReturnsAsync(Result.FromSuccess());
        _componentServiceMock
            .Setup(x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result<IDiscordInteractionResponse>.FromSuccess(new DiscordInteractionResponse()));

        // Act
        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("button"));

        // Assert
        response.Acknowledged.Should().BeTrue();
        response.Defer.Ephemeral.Should().BeTrue();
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
    public async Task Should_return_nothing_when_acknowledged_component_returns_no_response()
    {
        _componentInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.UpdateMessage));
        _restApplicationMock
            .Setup(x => x.CreateInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordInteractionResponseData>()))
            .ReturnsAsync(Result.FromSuccess());
        _componentServiceMock
            .Setup(x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result<IDiscordInteractionResponse>.FromSuccess(null!));

        var response = await CreateHandler().HandleInteractionAsync(CreateInteraction("button"));

        response.Acknowledged.Should().BeTrue();
        response.Response.Should().BeNull();
        _restApplicationMock.Verify(
            x => x.CreateInteractionResponseAsync(
                It.IsAny<ulong>(),
                It.IsAny<string>(),
                It.Is<DiscordInteractionResponseData>(data => data.Type == DiscordInteractionCallbackType.DeferredUpdateMessage)
            ),
            Times.Once
        );
    }

    [Test]
    public async Task Should_send_default_error_message_when_channel_message_defer_returns_no_response()
    {
        // Arrange
        SetUpChannelMessageDeferWithoutResponse();
        var handler = CreateHandler(new ComponentInteractionConfiguration { SendDefaultErrorMessage = true });

        // Act
        var response = await handler.HandleInteractionAsync(CreateInteraction("button"));

        // Assert
        response.Acknowledged.Should().BeTrue();
        response.Response.Should().NotBeNull();
    }

    [Test]
    public async Task Should_return_nothing_when_channel_message_defer_returns_no_response_without_default_error_message()
    {
        // Arrange
        SetUpChannelMessageDeferWithoutResponse();
        var handler = CreateHandler();

        // Act
        var response = await handler.HandleInteractionAsync(CreateInteraction("button"));

        // Assert
        response.Acknowledged.Should().BeTrue();
        response.Response.Should().BeNull();
    }

    [Test]
    public async Task Should_return_nothing_when_deferred_component_fails_without_default_error_message()
    {
        // Arrange
        _componentInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.ChannelMessage));
        _restApplicationMock
            .Setup(x => x.CreateInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordInteractionResponseData>()))
            .ReturnsAsync(Result.FromSuccess());
        _componentServiceMock
            .Setup(x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result<IDiscordInteractionResponse>.FromError(null!, new ErrorResult("failed")));
        var handler = CreateHandler();

        // Act
        var response = await handler.HandleInteractionAsync(CreateInteraction("button"));

        // Assert
        response.Acknowledged.Should().BeTrue();
        response.Response.Should().BeNull();
    }

    [Test]
    public void Should_throw_interaction_result_exception_when_component_fails_without_defer()
    {
        // Arrange
        _componentServiceMock
            .Setup(x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result<IDiscordInteractionResponse>.FromError(null!, new ErrorResult("failed")));
        var handler = CreateHandler();

        // Act & Assert
        Assert.ThrowsAsync<InteractionResultException>(() => handler.HandleInteractionAsync(CreateInteraction("button")));
    }

    private void SetUpChannelMessageDeferWithoutResponse()
    {
        _componentInfoMock.Setup(x => x.Defer).Returns(new InteractionDeferSettings(InteractionDeferMode.ChannelMessage));
        _restApplicationMock
            .Setup(x => x.CreateInteractionResponseAsync(It.IsAny<ulong>(), It.IsAny<string>(), It.IsAny<DiscordInteractionResponseData>()))
            .ReturnsAsync(Result.FromSuccess());
        _componentServiceMock
            .Setup(x => x.ExecuteComponentInteractionAsync(It.IsAny<IComponentInfo>(), It.IsAny<IComponentContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result<IDiscordInteractionResponse>.FromSuccess(null!));
    }

    private MessageComponentRequestHandler CreateHandler(ComponentInteractionConfiguration? configuration = null)
    {
        var serviceProvider = new ServiceCollection().BuildServiceProvider();
        var services = new InteractionHandlerServices(
            new InteractionContextFactory(new Mock<IDiscordRestGuild>().Object, new Mock<IDiscordRestChannel>().Object),
            new InteractionAcknowledger(_restApplicationMock.Object, new Mock<ILogger<InteractionAcknowledger>>().Object),
            new InteractionPipelineRunner([]),
            serviceProvider
        );

        return new MessageComponentRequestHandler(
            new Mock<ILogger<MessageComponentRequestHandler>>().Object,
            new OptionsWrapper<ComponentInteractionConfiguration>(configuration ?? new ComponentInteractionConfiguration()),
            _componentServiceMock.Object,
            services
        );
    }

    private static DiscordInteraction CreateInteraction(string customId)
    {
        return new DiscordInteraction(
            new DiscordInteractionData
            {
                RequestType = DiscordInteractionRequestType.MessageComponent,
                Data = new DiscordInteractionRequestData
                {
                    CustomId = customId,
                    ComponentType = DiscordComponentType.Button
                },
                User = new DiscordUserData { Id = 1 },
                ApplicationId = 2,
                ChannelId = 3,
                Token = "token"
            }
        );
    }
}