using System.Linq;
using Color_Chan.Discord.Commands.Services.Implementations.Builders;
using Color_Chan.Discord.Commands.Tests.Valid;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders;

[TestFixture]
public class SlashCommandGuildBuildServiceTests
{
    [Test]
    public void GetCommandRequirements_should_get_2_guildAttributes()
    {
        // Arrange
        var buildServiceLoggerMock = new Mock<ILogger<SlashCommandGuildBuildService>>();
        var buildService = new SlashCommandGuildBuildService(buildServiceLoggerMock.Object);

        // Act
        var guildAttributes = buildService.GetCommandGuilds(typeof(ValidMockCommandModule1).GetMethods().First());

        // Assert
        guildAttributes.Count().ShouldBe(2);
    }

    [Test]
    public void GetCommandRequirements_should_get_2_guildAttributes_with_values()
    {
        // Arrange
        var buildServiceLoggerMock = new Mock<ILogger<SlashCommandGuildBuildService>>();
        var buildService = new SlashCommandGuildBuildService(buildServiceLoggerMock.Object);

        // Act
        var guildAttributes = buildService.GetCommandGuilds(typeof(ValidMockCommandModule1).GetMethods().First()).ToList();

        // Assert
        guildAttributes.Count.ShouldBe(2);
        guildAttributes.First().GuildId.ShouldBe(ulong.MinValue);
        guildAttributes.Last().GuildId.ShouldBe(ulong.MaxValue);
    }
}