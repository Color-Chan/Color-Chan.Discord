using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.Models.Info;
using Color_Chan.Discord.Commands.Services.Builders;
using Color_Chan.Discord.Commands.Services.Implementations;
using Color_Chan.Discord.Commands.Services.Implementations.Builders;
using Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;
using Color_Chan.Discord.Core;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.Params.Application;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models.Application;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.Models.Application;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations;

[TestFixture]
public class SlashCommandAutoSyncServiceTests
{
    private const ulong ApplicationId = 1;
    private const ulong GuildId = 2;
    private const ulong CommandId = 3;

    [SetUp]
    public void SetUp()
    {
        _restApplication = new Mock<IDiscordRestApplication>(MockBehavior.Strict);
        SetupExisting();

        var buildService = new SlashCommandBuildService(
            new Mock<IInteractionRequirementBuildService>().Object,
            new Mock<ISlashCommandGuildBuildService>().Object,
            new Mock<ILogger<SlashCommandBuildService>>().Object,
            new Mock<ISlashCommandOptionBuildService>().Object
        );
        _syncService = new SlashCommandAutoSyncService(
            _restApplication.Object,
            new DiscordTokens("token", "key", ApplicationId),
            new Mock<ILogger<SlashCommandAutoSyncService>>().Object,
            buildService,
            Options.Create(new SlashCommandConfiguration())
        );
    }

    private readonly ErrorResult _error = new("Discord error");
    private Mock<IDiscordRestApplication> _restApplication = null!;
    private SlashCommandAutoSyncService _syncService = null!;

    [Test]
    public async Task Should_update_a_changed_setting_once()
    {
        // Arrange
        SetupExisting(CreateExisting("ban"));
        _restApplication
            .Setup(x => x.EditGlobalApplicationCommandAsync(ApplicationId, CommandId, It.IsAny<DiscordCreateApplicationCommand>(), It.IsAny<CancellationToken>()))
            .Callback((ulong _, ulong _, DiscordCreateApplicationCommand command, CancellationToken _) =>
                SetupExisting(CreateExisting("ban") with { DefaultMemberPermissions = command.DefaultMemberPermissions.Value })
            )
            .ReturnsAsync(Result<IDiscordApplicationCommand>.FromSuccess(new DiscordApplicationCommand(CreateExisting("ban"))));
        var command = CreateCommand();

        // Act
        var firstResult = await _syncService.UpdateApplicationCommandsAsync([command]);
        var secondResult = await _syncService.UpdateApplicationCommandsAsync([command]);

        // Assert
        firstResult.IsSuccessful.ShouldBeTrue();
        secondResult.IsSuccessful.ShouldBeTrue();
        _restApplication.Verify(
            x => x.EditGlobalApplicationCommandAsync(
                ApplicationId,
                CommandId,
                It.Is<DiscordCreateApplicationCommand>(c => c.DefaultMemberPermissions.Value == DiscordPermission.BanMembers),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task Should_return_the_error_of_a_failed_create(bool isGuildCommand)
    {
        // Arrange
        var failed = Result<IDiscordApplicationCommand>.FromError(null, _error);
        _restApplication
            .Setup(x => x.CreateGlobalApplicationCommandAsync(ApplicationId, It.IsAny<DiscordCreateApplicationCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failed);
        _restApplication
            .Setup(x => x.CreateGuildApplicationCommandAsync(ApplicationId, GuildId, It.IsAny<DiscordCreateApplicationCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failed);

        // Act
        var result = await _syncService.UpdateApplicationCommandsAsync([CreateCommand(isGuildCommand)]);

        // Assert
        result.IsSuccessful.ShouldBeFalse();
        result.ErrorResult.ShouldBe(_error);
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task Should_return_the_error_of_a_failed_update(bool isGuildCommand)
    {
        // Arrange
        SetupExisting(CreateExisting("ban"));
        var failed = Result<IDiscordApplicationCommand>.FromError(null, _error);
        _restApplication
            .Setup(x => x.EditGlobalApplicationCommandAsync(ApplicationId, CommandId, It.IsAny<DiscordCreateApplicationCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failed);
        _restApplication
            .Setup(x => x.EditGuildApplicationCommandAsync(ApplicationId, GuildId, CommandId, It.IsAny<DiscordCreateApplicationCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failed);

        // Act
        var result = await _syncService.UpdateApplicationCommandsAsync([CreateCommand(isGuildCommand)]);

        // Assert
        result.IsSuccessful.ShouldBeFalse();
        result.ErrorResult.ShouldBe(_error);
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task Should_return_the_error_of_a_failed_delete(bool isGuildCommand)
    {
        // Arrange
        SetupExisting(CreateExisting("ban") with { DefaultMemberPermissions = DiscordPermission.BanMembers }, CreateExisting("old"));
        _restApplication
            .Setup(x => x.DeleteGlobalApplicationCommandAsync(ApplicationId, CommandId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.FromError(_error));
        _restApplication
            .Setup(x => x.DeleteGuildApplicationCommandAsync(ApplicationId, GuildId, CommandId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.FromError(_error));

        // Act
        var result = await _syncService.UpdateApplicationCommandsAsync([CreateCommand(isGuildCommand)]);

        // Assert
        result.IsSuccessful.ShouldBeFalse();
        result.ErrorResult.ShouldBe(_error);
    }

    private void SetupExisting(params DiscordApplicationCommandData[] commands)
    {
        var existing = new List<IDiscordApplicationCommand>();
        foreach (var command in commands)
        {
            existing.Add(new DiscordApplicationCommand(command));
        }

        var result = Result<IReadOnlyList<IDiscordApplicationCommand>>.FromSuccess(existing);
        _restApplication.Setup(x => x.GetGlobalApplicationCommandsAsync(ApplicationId, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        _restApplication.Setup(x => x.GetGuildApplicationCommandsAsync(ApplicationId, GuildId, It.IsAny<CancellationToken>())).ReturnsAsync(result);
    }

    private static DiscordApplicationCommandData CreateExisting(string name)
    {
        return new DiscordApplicationCommandData { Id = CommandId, Name = name, Description = "desc" };
    }

    private static ISlashCommandInfo CreateCommand(bool isGuildCommand = false)
    {
        var module = typeof(CommandSettingsModule);
        var method = module.GetMethod(nameof(CommandSettingsModule.CommandAsync)).ShouldNotBeNull();

        return new SlashCommandInfo("ban", "desc", method, module.GetTypeInfo())
        {
            DefaultMemberPermissions = DiscordPermission.BanMembers,
            Guilds = isGuildCommand ? [new SlashCommandGuildAttribute(GuildId)] : null
        };
    }
}