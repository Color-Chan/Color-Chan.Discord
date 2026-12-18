using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Commands.Services;
using Color_Chan.Discord.Commands.Services.Implementations;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations;

[TestFixture]
public class InteractionMethodExecutorTests
{
    [SetUp]
    public void SetUp()
    {
        _requirementServiceMock = new Mock<IInteractionRequirementService>();
        _requirementServiceMock
            .Setup(x => x.ExecuteRequirementsAsync(It.IsAny<IEnumerable<InteractionRequirementAttribute>>(), It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result.FromSuccess);
        _executor = new InteractionMethodExecutor(new Mock<ILogger<InteractionMethodExecutor>>().Object, _requirementServiceMock.Object);
    }

    private Mock<IInteractionRequirementService> _requirementServiceMock = null!;
    private InteractionMethodExecutor _executor = null!;
    private readonly IServiceProvider _serviceProvider = new ServiceCollection().BuildServiceProvider();

    [Test]
    public async Task Should_set_context_and_pass_arguments()
    {
        var context = new SlashCommandContext();
        var method = typeof(TestModule).GetMethod(nameof(TestModule.EchoAsync))!;

        var result = await _executor.ExecuteAsync(method, ["hello"], context, null, _serviceProvider);

        result.IsSuccessful.ShouldBeTrue();
        result.Entity!.Data!.Content.ShouldBe($"hello {nameof(TestModule.EchoAsync)}");
        context.MethodName.ShouldBe(nameof(TestModule.EchoAsync));
    }

    [Test]
    public async Task Should_not_invoke_method_when_requirement_fails()
    {
        _requirementServiceMock
            .Setup(x => x.ExecuteRequirementsAsync(It.IsAny<IEnumerable<InteractionRequirementAttribute>>(), It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>()))
            .ReturnsAsync(Result.FromError(new ErrorResult("requirement failed")));
        var method = typeof(TestModule).GetMethod(nameof(TestModule.ThrowAsync))!;

        var result = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), null, _serviceProvider);

        result.IsSuccessful.ShouldBeFalse();
        result.ErrorResult!.ErrorMessage.ShouldBe("requirement failed");
    }

    [Test]
    public async Task Should_return_exception_thrown_by_requirement_without_inner_exception()
    {
        _requirementServiceMock
            .Setup(x => x.ExecuteRequirementsAsync(It.IsAny<IEnumerable<InteractionRequirementAttribute>>(), It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>()))
            .ThrowsAsync(new InvalidOperationException("requirement crashed"));
        var method = typeof(TestModule).GetMethod(nameof(TestModule.EchoAsync))!;

        var result = await _executor.ExecuteAsync(method, ["hello"], new SlashCommandContext(), null, _serviceProvider);

        result.IsSuccessful.ShouldBeFalse();
        (result.ErrorResult as ExceptionResult)!.Exception.ShouldBeOfType<InvalidOperationException>();
    }

    [Test]
    public async Task Should_return_exception_thrown_by_method()
    {
        var method = typeof(TestModule).GetMethod(nameof(TestModule.ThrowAsync))!;

        var result = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), null, _serviceProvider);

        result.IsSuccessful.ShouldBeFalse();
        (result.ErrorResult as ExceptionResult)!.Exception.Message.ShouldBe("method crashed");
    }

    [Test]
    public async Task Should_fail_when_method_has_wrong_return_type()
    {
        var method = typeof(TestModule).GetMethod(nameof(TestModule.WrongReturnType))!;

        var result = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), null, _serviceProvider);

        result.IsSuccessful.ShouldBeFalse();
        result.ErrorResult!.ErrorMessage.ShouldContain(nameof(TestModule.WrongReturnType), Case.Sensitive);
    }

    [Test]
    public async Task Should_inject_new_dependencies_for_every_execution()
    {
        var serviceProvider = new ServiceCollection().AddTransient<Dependency>().BuildServiceProvider();
        var method = typeof(DependencyModule).GetMethod(nameof(DependencyModule.GetDependencyIdAsync))!;

        var first = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), null, serviceProvider);
        var second = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), null, serviceProvider);

        first.IsSuccessful.ShouldBeTrue();
        second.IsSuccessful.ShouldBeTrue();
        first.Entity!.Data!.Content.ShouldNotBe(second.Entity!.Data!.Content);
    }

    public class Dependency
    {
        public Guid Id { get; } = Guid.NewGuid();
    }

    [Test]
    public async Task Should_create_module_with_multiple_constructors()
    {
        // Arrange
        var serviceProvider = new ServiceCollection().AddTransient<Dependency>().BuildServiceProvider();
        var method = typeof(MultipleConstructorsModule).GetMethod(nameof(MultipleConstructorsModule.GetConstructorAsync))!;

        // Act
        var result = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), null, serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity!.Data!.Content.ShouldBe("dependency");
    }

    [Test]
    public async Task Should_return_error_when_module_dependency_is_missing()
    {
        // Arrange
        var method = typeof(DependencyModule).GetMethod(nameof(DependencyModule.GetDependencyIdAsync))!;

        // Act
        var result = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), null, _serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBeFalse();
        result.ErrorResult.ShouldBeOfType<ExceptionResult>();
        _requirementServiceMock.Verify(
            x => x.ExecuteRequirementsAsync(It.IsAny<IEnumerable<InteractionRequirementAttribute>>(), It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>()),
            Times.Never
        );
    }

    [Test]
    public async Task Should_notify_requirements_when_method_returns_error()
    {
        // Arrange
        var requirementMock = CreateRequirementMock();
        var method = typeof(TestModule).GetMethod(nameof(TestModule.FailAsync))!;

        // Act
        var result = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), [requirementMock.Object], _serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBeFalse();
        requirementMock.Verify(x => x.OnInteractionFailedAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Should_notify_requirements_when_method_throws()
    {
        // Arrange
        var requirementMock = CreateRequirementMock();
        var method = typeof(TestModule).GetMethod(nameof(TestModule.ThrowAsync))!;

        // Act
        var result = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), [requirementMock.Object], _serviceProvider);

        // Assert
        (result.ErrorResult as ExceptionResult)!.Exception.Message.ShouldBe("method crashed");
        requirementMock.Verify(x => x.OnInteractionFailedAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Should_not_notify_requirements_when_method_succeeds()
    {
        // Arrange
        var requirementMock = CreateRequirementMock();
        var method = typeof(TestModule).GetMethod(nameof(TestModule.EchoAsync))!;

        // Act
        var result = await _executor.ExecuteAsync(method, ["hello"], new SlashCommandContext(), [requirementMock.Object], _serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        requirementMock.Verify(x => x.OnInteractionFailedAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Should_keep_method_result_when_failure_handler_throws()
    {
        // Arrange
        var requirementMock = CreateRequirementMock();
        requirementMock.Setup(x => x.OnInteractionFailedAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("handler crashed"));
        var method = typeof(TestModule).GetMethod(nameof(TestModule.FailAsync))!;

        // Act
        var result = await _executor.ExecuteAsync(method, null, new SlashCommandContext(), [requirementMock.Object], _serviceProvider);

        // Assert
        result.ErrorResult!.ErrorMessage.ShouldBe("command failed");
    }

    private static Mock<InteractionRequirementAttribute> CreateRequirementMock()
    {
        var requirementMock = new Mock<InteractionRequirementAttribute>();
        requirementMock.Setup(x => x.OnInteractionFailedAsync(It.IsAny<IInteractionContext>(), It.IsAny<IServiceProvider>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        return requirementMock;
    }

    public class MultipleConstructorsModule : SlashCommandModule
    {
        private readonly string _constructor;

        public MultipleConstructorsModule()
        {
            _constructor = "parameterless";
        }

        // ReSharper disable once UnusedParameter.Local - the parameter only exists so DI picks this constructor.
        public MultipleConstructorsModule(Dependency dependency)
        {
            _constructor = "dependency";
        }

        public Task<Result<IDiscordInteractionResponse>> GetConstructorAsync()
        {
            return Task.FromResult(FromSuccess(_constructor));
        }
    }

    public class DependencyModule(Dependency dependency) : SlashCommandModule
    {
        public Task<Result<IDiscordInteractionResponse>> GetDependencyIdAsync()
        {
            return Task.FromResult(FromSuccess(dependency.Id.ToString()));
        }
    }

    public class TestModule : SlashCommandModule
    {
        public Task<Result<IDiscordInteractionResponse>> EchoAsync(string text)
        {
            return Task.FromResult(FromSuccess($"{text} {Context.MethodName}"));
        }

        public Task<Result<IDiscordInteractionResponse>> ThrowAsync()
        {
            throw new Exception("method crashed");
        }

        public Task<Result<IDiscordInteractionResponse>> FailAsync()
        {
            return Task.FromResult(Result<IDiscordInteractionResponse>.FromError(default, new ErrorResult("command failed")));
        }

        public string WrongReturnType()
        {
            return string.Empty;
        }
    }
}