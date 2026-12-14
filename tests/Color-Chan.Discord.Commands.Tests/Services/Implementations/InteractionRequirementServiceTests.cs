using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services.Implementations;
using Color_Chan.Discord.Commands.Tests.Valid;
using Color_Chan.Discord.Commands.Tests.Valid.Requirements;
using Color_Chan.Discord.Core.Results;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations;

[TestFixture]
public class InteractionRequirementServiceTests
{
    [TestCase(0, true)]
    [TestCase(1, false)]
    [TestCase(2, true)]
    public async Task ExecuteSlashCommandRequirementsAsync_should_get_one_error(int methodIndex, bool shouldHaveError)
    {
        // Arrange
        var requirementServiceLoggerMock = new Mock<ILogger<InteractionRequirementService>>();
        var contextMock = new Mock<ISlashCommandContext>();
        var serviceProviderMock = new Mock<IServiceProvider>();
        var requirementService = new InteractionRequirementService(requirementServiceLoggerMock.Object);

        var module = typeof(ValidMockCommandModule1).GetTypeInfo();
        var method = module.GetMethods()[methodIndex];
        var requirementsAttributes = method.GetCustomAttributes<BoolRequirement>();
        var commandInfo = new SlashCommandInfo("test", "desc", false, method, module)
        {
            Requirements = requirementsAttributes
        };

        // Act
        var result = await requirementService.ExecuteRequirementsAsync(commandInfo.Requirements, contextMock.Object, serviceProviderMock.Object).ConfigureAwait(false);

        // Assert
        result.IsSuccessful.ShouldBe(!shouldHaveError);
    }

    [Test]
    public async Task ExecuteRequirementsAsync_should_notify_passed_requirements_when_a_later_one_fails()
    {
        // Arrange
        var requirementService = new InteractionRequirementService(new Mock<ILogger<InteractionRequirementService>>().Object);
        var context = new Mock<IInteractionContext>().Object;
        var serviceProvider = new Mock<IServiceProvider>().Object;
        var passingMock = CreateRequirementMock(Result.FromSuccess());
        var failingMock = CreateRequirementMock(Result.FromError(new ErrorResult("failed")));

        // Act
        var result = await requirementService.ExecuteRequirementsAsync([passingMock.Object, failingMock.Object], context, serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBeFalse();
        passingMock.Verify(x => x.OnInteractionFailedAsync(context, serviceProvider, It.IsAny<CancellationToken>()), Times.Once);
        failingMock.Verify(x => x.OnInteractionFailedAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task ExecuteRequirementsAsync_should_notify_passed_requirements_when_a_later_one_throws()
    {
        // Arrange
        var requirementService = new InteractionRequirementService(new Mock<ILogger<InteractionRequirementService>>().Object);
        var context = new Mock<IInteractionContext>().Object;
        var serviceProvider = new Mock<IServiceProvider>().Object;
        var passingMock = CreateRequirementMock(Result.FromSuccess());
        var throwingMock = CreateRequirementMock(Result.FromSuccess());
        throwingMock.Setup(x => x.CheckRequirementAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>()))
            .ThrowsAsync(new InvalidOperationException("requirement crashed"));

        // Act
        var exception = await Should.ThrowAsync<InvalidOperationException>(() => requirementService.ExecuteRequirementsAsync([passingMock.Object, throwingMock.Object], context, serviceProvider));

        // Assert
        exception.Message.ShouldBe("requirement crashed");
        passingMock.Verify(x => x.OnInteractionFailedAsync(context, serviceProvider, It.IsAny<CancellationToken>()), Times.Once);
        throwingMock.Verify(x => x.OnInteractionFailedAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Mock<InteractionRequirementAttribute> CreateRequirementMock(Result checkResult)
    {
        var requirementMock = new Mock<InteractionRequirementAttribute>();
        requirementMock.Setup(x => x.CheckRequirementAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(checkResult);
        requirementMock.Setup(x => x.OnInteractionFailedAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        return requirementMock;
    }
}