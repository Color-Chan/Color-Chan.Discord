using System.Linq;
using Color_Chan.Discord.Commands.Models;
using Color_Chan.Discord.Commands.Services.Builders;
using Color_Chan.Discord.Commands.Services.Implementations.Builders;
using Color_Chan.Discord.Commands.Tests.Valid;
using Color_Chan.Discord.Commands.Tests.Valid2;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders;

[TestFixture]
public class ModalBuildServiceTests
{
    [Test]
    public void Should_build_modal_infos()
    {
        // Arrange
        var buildService = new ModalBuildService(new Mock<ILogger<ModalBuildService>>().Object, new Mock<IInteractionRequirementBuildService>().Object);

        // Act
        var modals = buildService.BuildModalInfos(typeof(ValidMockModalModule).Assembly).ToList();

        // Assert
        modals.Select(x => x.CustomId).ShouldBe(new[] { "modal1", "modal2" }, true);
        var deferred = modals.Single(x => x.CustomId == "modal2");
        deferred.Defer.Mode.ShouldBe(InteractionDeferMode.ChannelMessage);
        deferred.Defer.Ephemeral.ShouldBeTrue();
        deferred.ModalMethod.Name.ShouldBe(nameof(ValidMockModalModule.Modal2Async));
    }

    [Test]
    public void Should_find_no_modals_in_assembly_without_modal_modules()
    {
        // Arrange
        var buildService = new ModalBuildService(new Mock<ILogger<ModalBuildService>>().Object, new Mock<IInteractionRequirementBuildService>().Object);

        // Act
        var modals = buildService.BuildModalInfos(typeof(ValidMockCommandModule1).Assembly);

        // Assert
        modals.ShouldBeEmpty();
    }
}