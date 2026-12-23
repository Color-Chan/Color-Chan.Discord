using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.API.Rest;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Rest.Tests.API.Rest;

[TestFixture]
public class DiscordRestApplicationTests
{
    [Test]
    public async Task GetGuildApplicationCommandPermissionsAsync_should_return_one_object_for_a_single_command()
    {
        // Arrange
        const string endpoint = "applications/1/guilds/2/commands/3/permissions";
        var data = new DiscordGuildApplicationCommandPermissionsData { CommandId = 3 };
        var httpClient = new Mock<IDiscordHttpClient>(MockBehavior.Strict);
        httpClient
            .Setup(x => x.GetAsync<DiscordGuildApplicationCommandPermissionsData>(endpoint, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<DiscordGuildApplicationCommandPermissionsData>.FromSuccess(data));
        var restApplication = new DiscordRestApplication(httpClient.Object);

        // Act
        var result = await restApplication.GetGuildApplicationCommandPermissionsAsync(1, 2, 3);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldNotBeNull();
        result.Entity.CommandId.ShouldBe(3ul);
    }

    [Test]
    public async Task GetGuildApplicationCommandPermissionsAsync_should_return_a_list_for_all_commands()
    {
        // Arrange
        const string endpoint = "applications/1/guilds/2/commands/permissions";
        var data = new List<DiscordGuildApplicationCommandPermissionsData>
        {
            new() { CommandId = 3 },
            new() { CommandId = 4 }
        };
        var httpClient = new Mock<IDiscordHttpClient>(MockBehavior.Strict);
        httpClient
            .Setup(x => x.GetAsync<IReadOnlyList<DiscordGuildApplicationCommandPermissionsData>>(endpoint, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<DiscordGuildApplicationCommandPermissionsData>>.FromSuccess(data));
        var restApplication = new DiscordRestApplication(httpClient.Object);

        // Act
        var result = await restApplication.GetGuildApplicationCommandPermissionsAsync(1, 2);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldNotBeNull();
        result.Entity.Count.ShouldBe(2);
    }
}