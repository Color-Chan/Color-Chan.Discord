using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Exceptions;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services.Builders;
using Color_Chan.Discord.Commands.Services.Implementations.Builders;
using Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders;

[TestFixture]
public class SlashCommandSettingsTests
{
    [SetUp]
    public void SetUp()
    {
        _logger = new Mock<ILogger<SlashCommandBuildService>>();
        _buildService = new SlashCommandBuildService(
            new Mock<IInteractionRequirementBuildService>().Object,
            new Mock<ISlashCommandGuildBuildService>().Object,
            _logger.Object,
            new Mock<ISlashCommandOptionBuildService>().Object
        );
    }

    private Mock<ILogger<SlashCommandBuildService>> _logger = null!;
    private SlashCommandBuildService _buildService = null!;

    [TestCase(typeof(CommandSettingsModule))]
    [TestCase(typeof(CommandGroupSettingsModule))]
    public void Should_read_the_settings_of_commands_and_groups(Type module)
    {
        // Act
        var command = BuildCommand(module, "all");

        // Assert
        command.DefaultMemberPermissions.ShouldBe(DiscordPermission.BanMembers);
        command.Contexts.ShouldBe([DiscordInteractionContextType.Guild]);
        command.IntegrationTypes.ShouldBe([DiscordApplicationIntegrationType.UserInstall]);
        command.IsNsfw.ShouldBeTrue();
    }

    [Test]
    public void Should_keep_settings_that_are_not_set_null()
    {
        // Act
        var command = BuildCommand(typeof(CommandSettingsModule), "none");

        // Assert
        command.DefaultMemberPermissions.ShouldBeNull();
        command.Contexts.ShouldBeNull();
        command.IntegrationTypes.ShouldBeNull();
        command.IsNsfw.ShouldBeFalse();
    }

    [Test]
    public void Should_tell_no_permissions_apart_from_not_set()
    {
        // Act
        var command = BuildCommand(typeof(CommandSettingsModule), "admin");

        // Assert
        command.DefaultMemberPermissions.ShouldBe(DiscordPermission.None);
    }

    [TestCase(typeof(SubCommandWithSettingsModule))]
    [TestCase(typeof(SubCommandGroupWithSettingsModule))]
    public void Should_not_allow_settings_on_sub_commands(Type module)
    {
        // Act & Assert
        Should.Throw<InvalidSlashCommandSettingsException>(() => BuildCommand(module, "group"));
    }

    [Test]
    public void Should_not_allow_settings_on_a_group_attribute_that_is_not_used()
    {
        // Act & Assert
        Should.Throw<InvalidSlashCommandSettingsException>(() => BuildCommand(typeof(UnusedGroupSettingsModule), "purge"));
    }

    [Test]
    public void Should_send_all_settings_of_global_commands()
    {
        // Arrange
        var command = BuildCommand(typeof(CommandSettingsModule), "all");

        // Act
        var result = _buildService.BuildSlashCommandsParams([command]).Single();

        // Assert
        result.DefaultMemberPermissions.Value.ShouldBe(DiscordPermission.BanMembers);
        result.Contexts.Value.ShouldBe([DiscordInteractionContextType.Guild]);
        result.IntegrationTypes.ShouldBe([DiscordApplicationIntegrationType.UserInstall]);
        result.IsNsfw.ShouldBe(true);
        VerifyWarnings(Times.Never());
    }

    [Test]
    public void Should_clear_settings_that_are_not_set()
    {
        // Arrange
        var command = BuildCommand(typeof(CommandSettingsModule), "none");

        // Act
        var result = _buildService.BuildSlashCommandsParams([command]).Single();

        // Assert
        result.DefaultMemberPermissions.HasValue.ShouldBeTrue();
        result.DefaultMemberPermissions.Value.ShouldBeNull();
        result.Contexts.HasValue.ShouldBeTrue();
        result.Contexts.Value.ShouldBeNull();
        result.IntegrationTypes.ShouldBeNull();
        result.IsNsfw.ShouldBe(false);
    }

    [TestCase("all", 1)]
    [TestCase("none", 0)]
    public void Should_not_send_global_settings_of_guild_commands(string name, int warnings)
    {
        // Arrange
        var command = BuildCommand(typeof(CommandSettingsModule), name);
        command.Guilds = new List<SlashCommandGuildAttribute> { new(1) };

        // Act
        var result = _buildService.BuildSlashCommandsParams([command]).Single();

        // Assert
        result.DefaultMemberPermissions.Value.ShouldBe(command.DefaultMemberPermissions);
        result.IsNsfw.ShouldBe(command.IsNsfw);
        result.Contexts.HasValue.ShouldBeFalse();
        result.IntegrationTypes.ShouldBeNull();
        VerifyWarnings(Times.Exactly(warnings));
    }

    private ISlashCommandInfo BuildCommand(Type module, string name)
    {
        var assembly = new Mock<Assembly>();
        assembly.Setup(x => x.DefinedTypes).Returns([module.GetTypeInfo()]);

        return _buildService.BuildSlashCommandInfos(assembly.Object).Single(x => x.Key == name).Value;
    }

    private void VerifyWarnings(Times times)
    {
        _logger.Verify(
            x => x.Log(LogLevel.Warning, It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), It.IsAny<Exception?>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            times
        );
    }
}