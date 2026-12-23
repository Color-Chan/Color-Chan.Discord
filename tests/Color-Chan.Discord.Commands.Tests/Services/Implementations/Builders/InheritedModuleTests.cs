using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Attributes.ProvidedRequirements;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Commands.Services.Implementations;
using Color_Chan.Discord.Commands.Services.Implementations.Builders;
using Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;
using Color_Chan.Discord.Rest.Models.Guild;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders;

[TestFixture]
public class InheritedModuleTests
{
    private readonly InteractionRequirementBuildService _requirementBuildService = new(NullLogger<InteractionRequirementBuildService>.Instance);
    private readonly IServiceProvider _serviceProvider = new ServiceCollection().BuildServiceProvider();

    [Test]
    public async Task Should_apply_module_requirements_to_inherited_commands()
    {
        // Arrange
        var command = BuildSlashCommandBuildService().BuildSlashCommandInfos(CreateAssembly(typeof(InheritedCommandModule))).Single().Value;

        // Act & Assert
        await ShouldRequireAdministratorAsync(command.CommandMethod!, command.Requirements, new SlashCommandContext(CreateContext(DiscordPermission.None)));
    }

    [Test]
    public async Task Should_apply_module_requirements_to_inherited_sub_commands()
    {
        // Arrange
        var group = BuildSlashCommandBuildService().BuildSlashCommandInfos(CreateAssembly(typeof(InheritedCommandGroupModule))).Single().Value;
        var command = group.CommandOptions!.Single();

        // Act & Assert
        await ShouldRequireAdministratorAsync(command.CommandMethod!, command.Requirements, new SlashCommandContext(CreateContext(DiscordPermission.None)));
    }

    [Test]
    public async Task Should_apply_module_requirements_to_inherited_components()
    {
        // Arrange
        var buildService = new ComponentBuildService(NullLogger<ComponentBuildService>.Instance, _requirementBuildService);
        var component = buildService.BuildComponentInfos(CreateAssembly(typeof(InheritedComponentModule))).Single();

        // Act & Assert
        await ShouldRequireAdministratorAsync(component.ComponentMethod, component.Requirements, new ComponentContext(CreateContext(DiscordPermission.None)));
    }

    [Test]
    public async Task Should_apply_module_requirements_to_inherited_modals()
    {
        // Arrange
        var buildService = new ModalBuildService(NullLogger<ModalBuildService>.Instance, _requirementBuildService);
        var modal = buildService.BuildModalInfos(CreateAssembly(typeof(InheritedModalModule))).Single();

        // Act & Assert
        await ShouldRequireAdministratorAsync(modal.ModalMethod, modal.Requirements, new ModalContext(CreateContext(DiscordPermission.None)));
    }

    [Test]
    public async Task Should_execute_inherited_commands_on_the_registered_module()
    {
        // Arrange
        var command = BuildSlashCommandBuildService().BuildSlashCommandInfos(CreateAssembly(typeof(InheritedCommandModule))).Single().Value;
        var context = new SlashCommandContext(CreateContext(DiscordPermission.Administrator));

        // Act
        var result = await CreateExecutor().ExecuteAsync(command.CommandMethod!, null, context, command.Requirements, _serviceProvider);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity!.Data!.Content.ShouldBe(nameof(InheritedCommandModule));
    }

    [Test]
    public void Should_apply_module_guilds_to_inherited_commands()
    {
        // Act
        var command = BuildSlashCommandBuildService().BuildSlashCommandInfos(CreateAssembly(typeof(InheritedCommandModule))).Single().Value;

        // Assert
        command.Guilds!.Select(x => x.GuildId).ShouldBe([1UL]);
    }

    private async Task ShouldRequireAdministratorAsync(MethodInfo method, IEnumerable<InteractionRequirementAttribute>? requirements, IInteractionContext context)
    {
        var requirementList = requirements!.ToList();
        requirementList.ShouldHaveSingleItem().ShouldBeOfType<RequireUserPermissionAttribute>();

        var result = await CreateExecutor().ExecuteAsync(method, null, context, requirementList, _serviceProvider);
        result.IsSuccessful.ShouldBeFalse();
        result.ErrorResult!.ErrorMessage.ShouldBe("User did not meet permission requirements");
    }

    private SlashCommandBuildService BuildSlashCommandBuildService()
    {
        return new SlashCommandBuildService(
            _requirementBuildService,
            new SlashCommandGuildBuildService(NullLogger<SlashCommandGuildBuildService>.Instance),
            NullLogger<SlashCommandBuildService>.Instance,
            new SlashCommandOptionBuildService(NullLogger<SlashCommandOptionBuildService>.Instance)
        );
    }

    private static InteractionMethodExecutor CreateExecutor()
    {
        return new InteractionMethodExecutor(
            NullLogger<InteractionMethodExecutor>.Instance,
            new InteractionRequirementService(NullLogger<InteractionRequirementService>.Instance)
        );
    }

    private static InteractionContext CreateContext(DiscordPermission permissions)
    {
        return new InteractionContext
        {
            GuildId = 10,
            Member = new DiscordGuildMember(new DiscordGuildMemberData { Permissions = permissions })
        };
    }

    private static Assembly CreateAssembly(Type module)
    {
        var assembly = new Mock<Assembly>();
        assembly.Setup(x => x.DefinedTypes).Returns([module.GetTypeInfo()]);
        return assembly.Object;
    }
}