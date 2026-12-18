using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.InteractionHandlers;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Commands.Services.Builders;
using Color_Chan.Discord.Commands.Services.Implementations;
using Color_Chan.Discord.Commands.Services.Implementations.Builders;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Models.Interaction;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations;

[TestFixture]
public class ComponentServiceTests
{
    private const string MenuActionItemCustomId = "component-service-tests-menu-action";

    [SetUp]
    public async Task SetUp()
    {
        var requirementBuildServiceMock = new Mock<IInteractionRequirementBuildService>();
        requirementBuildServiceMock.Setup(x => x.GetCommandRequirements(It.IsAny<MethodInfo>())).Returns(new List<InteractionRequirementAttribute>());

        _componentService = new ComponentService(
            new Mock<ILogger<ComponentService>>().Object,
            new ComponentBuildService(new Mock<ILogger<ComponentBuildService>>().Object, requirementBuildServiceMock.Object),
            new InteractionMethodExecutor(
                new Mock<ILogger<InteractionMethodExecutor>>().Object,
                new InteractionRequirementService(new Mock<ILogger<InteractionRequirementService>>().Object)
            )
        );
        await _componentService.AddComponentsAsync(typeof(ComponentServiceTests).Assembly);
    }

    private ComponentService _componentService = null!;

    [Test]
    public void Should_register_menu_action_item_component()
    {
        // Act
        var componentInfo = _componentService.SearchComponent(MenuActionItemCustomId);

        // Assert
        componentInfo.ShouldNotBeNull().Type.ShouldBe(DiscordComponentType.MenuActionItem);
    }

    [Test]
    public async Task Should_route_menu_action_item_interaction_to_handler()
    {
        // Arrange
        var handler = CreateHandler();
        var interaction = CreateInteraction($"{MenuActionItemCustomId};role", DiscordComponentType.MenuActionItem);

        // Act
        var response = await handler.HandleInteractionAsync(interaction);

        // Assert
        response.Acknowledged.ShouldBeFalse();
        response.Response.ShouldNotBeNull().Data.ShouldNotBeNull().Content.ShouldBe("menu action role");
    }

    [Test]
    public async Task Should_reject_interaction_with_different_component_type()
    {
        // Arrange
        var componentInfo = _componentService.SearchComponent(MenuActionItemCustomId).ShouldNotBeNull();
        var context = new ComponentContext
        {
            Data = new DiscordInteractionRequest(
                new DiscordInteractionRequestData
                {
                    CustomId = MenuActionItemCustomId,
                    ComponentType = DiscordComponentType.Button
                }
            )
        };

        // Act
        var result = await _componentService.ExecuteComponentInteractionAsync(componentInfo, context, new ServiceCollection().BuildServiceProvider());

        // Assert
        result.IsSuccessful.ShouldBeFalse();
    }

    private MessageComponentRequestHandler CreateHandler()
    {
        var serviceProvider = new ServiceCollection().BuildServiceProvider();
        var services = new InteractionHandlerServices(
            new InteractionContextFactory(new Mock<IDiscordRestGuild>().Object, new Mock<IDiscordRestChannel>().Object),
            new InteractionAcknowledger(new Mock<IDiscordRestApplication>().Object, new Mock<ILogger<InteractionAcknowledger>>().Object),
            new InteractionPipelineRunner([]),
            serviceProvider
        );

        return new MessageComponentRequestHandler(
            new Mock<ILogger<MessageComponentRequestHandler>>().Object,
            new OptionsWrapper<ComponentInteractionConfiguration>(new ComponentInteractionConfiguration()),
            _componentService,
            services
        );
    }

    private static DiscordInteraction CreateInteraction(string customId, DiscordComponentType componentType)
    {
        return new DiscordInteraction(
            new DiscordInteractionData
            {
                RequestType = DiscordInteractionRequestType.MessageComponent,
                Data = new DiscordInteractionRequestData
                {
                    CustomId = customId,
                    ComponentType = componentType
                },
                User = new DiscordUserData { Id = 1 },
                ApplicationId = 2,
                ChannelId = 3,
                Token = "token"
            }
        );
    }

    public class MenuActionItemTestModule : ComponentInteractionModule
    {
        [Component(MenuActionItemCustomId, DiscordComponentType.MenuActionItem)]
        public Task<Result<IDiscordInteractionResponse>> HandleMenuActionAsync()
        {
            return Task.FromResult(FromSuccess($"menu action {string.Join(",", Context.Args)}"));
        }
    }
}
