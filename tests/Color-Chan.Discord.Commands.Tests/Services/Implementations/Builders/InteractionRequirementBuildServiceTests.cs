using System.Linq;
using Color_Chan.Discord.Commands.Services.Implementations.Builders;
using Color_Chan.Discord.Commands.Tests.Valid;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders;

[TestFixture]
public class InteractionRequirementBuildServiceTests
{
    [Test]
    public void Should_get_one_requirementAttribute_from_CommandMethod14()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<InteractionRequirementBuildService>>();
        var buildService = new InteractionRequirementBuildService(loggerMock.Object);

        // Act
        var attributes = buildService.GetCommandRequirements(typeof(ValidMockCommandModule5).GetMethod(nameof(ValidMockCommandModule5.CommandMethod14Async))!);

        // Assert
        attributes.Count().ShouldBe(7);
    }
}