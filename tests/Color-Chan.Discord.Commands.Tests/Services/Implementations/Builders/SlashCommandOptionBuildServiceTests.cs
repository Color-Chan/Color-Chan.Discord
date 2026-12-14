using System.Linq;
using Color_Chan.Discord.Commands.Services.Implementations.Builders;
using Color_Chan.Discord.Commands.Tests.Valid;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders;

[TestFixture]
public class SlashCommandOptionBuildServiceTests
{
    [Test]
    public void GetCommandOptions_should_get_2_options()
    {
        // Arrange
        var buildServiceLoggerMock = new Mock<ILogger<SlashCommandOptionBuildService>>();
        var buildService = new SlashCommandOptionBuildService(buildServiceLoggerMock.Object);

        // Act
        var commandOptions = buildService.GetCommandOptions(typeof(ValidMockCommandModule1).GetMethods().First()).ToList();

        // Assert
        commandOptions.Count.ShouldBe(2);
        var first = commandOptions.First();
        first.Type.ShouldBe(DiscordApplicationCommandOptionType.String);
        first.Name.ShouldBe("RoleName");
        first.Description.ShouldBe("A RoleName.");
        var last = commandOptions.Last();
        last.Type.ShouldBe(DiscordApplicationCommandOptionType.Integer);
        last.Name.ShouldBe("Number");
        last.IsRequired.ShouldBe(false);
        last.Description.ShouldBe("A random number.");
    }

    [Test]
    public void GetCommandOptions_should_get_2_options_with_choices()
    {
        // Arrange
        var buildServiceLoggerMock = new Mock<ILogger<SlashCommandOptionBuildService>>();
        var buildService = new SlashCommandOptionBuildService(buildServiceLoggerMock.Object);

        // Act
        var commandOptions = buildService.GetCommandOptions(typeof(ValidMockCommandModule1).GetMethods()[1]).ToList();

        // Assert
        commandOptions.Count.ShouldBe(2);
        var first = commandOptions.First();

        var index = 1;
        foreach (var choice in first.Choices!)
        {
            choice.Key.ShouldBe($"RoleName {index}");
            choice.Value.ShouldBe($"RoleName{index}");
            index++;
        }

        var last = commandOptions.Last();
        index = 1;
        foreach (var choice in last.Choices!)
        {
            choice.Key.ShouldBe($"Value name {index}");
            choice.Value.ShouldBe($"{index}");
            index++;
        }
    }
}