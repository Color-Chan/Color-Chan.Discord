using System;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services;
using Color_Chan.Discord.Commands.Services.Builders;
using Color_Chan.Discord.Commands.Services.Implementations;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations;

[TestFixture]
public class ModalServiceTests
{
    [Test]
    public async Task Should_find_registered_modal()
    {
        // Arrange
        var modal = CreateModalInfo("feedback");
        var service = CreateService(modal);

        // Act
        await service.AddModalsAsync();

        // Assert
        service.SearchModal("feedback").ShouldBe(modal);
        service.SearchModal("unknown").ShouldBeNull();
    }

    [Test]
    public async Task Should_throw_when_two_modals_have_the_same_custom_id()
    {
        // Arrange
        var service = CreateService(CreateModalInfo("feedback"), CreateModalInfo("feedback"));

        // Act & Assert
        await Should.ThrowAsync<InvalidOperationException>(() => service.AddModalsAsync());
    }

    private static ModalService CreateService(params IModalInfo[] modals)
    {
        var buildServiceMock = new Mock<IModalBuildService>();
        buildServiceMock.Setup(x => x.BuildModalInfos(It.IsAny<Assembly[]>())).Returns(modals);

        return new ModalService(new Mock<ILogger<ModalService>>().Object, buildServiceMock.Object, new Mock<IInteractionMethodExecutor>().Object);
    }

    private static ModalInfo CreateModalInfo(string customId)
    {
        var method = typeof(ModalServiceTests).GetMethod(nameof(Should_find_registered_modal))!;
        return new ModalInfo(customId, method, typeof(ModalServiceTests).GetTypeInfo(), new InteractionDeferSettings(InteractionDeferMode.None));
    }
}