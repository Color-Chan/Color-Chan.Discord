using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.API.Rest;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Rest.Tests.API.Rest;

[TestFixture]
public class DiscordRestChannelTests
{
    [TestCase(true, "True")]
    [TestCase(false, "False")]
    public async Task GetChannelMemberPermissionsAsync_should_return_the_permissions(bool isImplicit, string expectedQuery)
    {
        // Arrange
        var data = new DiscordPermissionsData { Permissions = DiscordPermission.ViewChannel | DiscordPermission.PinMessages };
        var expectedQueries = new List<KeyValuePair<string, string>> { new("implicit", expectedQuery) };
        var httpClient = new Mock<IDiscordHttpClient>(MockBehavior.Strict);
        httpClient
            .Setup(x => x.GetAsync<DiscordPermissionsData>("channels/1/permissions/member/2", expectedQueries, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<DiscordPermissionsData>.FromSuccess(data));
        var restChannel = new DiscordRestChannel(httpClient.Object);

        // Act
        var result = await restChannel.GetChannelMemberPermissionsAsync(1, 2, isImplicit);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldBe(DiscordPermission.ViewChannel | DiscordPermission.PinMessages);
    }

    [Test]
    public async Task GetChannelMemberPermissionsAsync_should_return_null_when_the_request_failed()
    {
        // Arrange
        var error = new ErrorResult("Missing access");
        var httpClient = new Mock<IDiscordHttpClient>(MockBehavior.Strict);
        httpClient
            .Setup(x => x.GetAsync<DiscordPermissionsData>("channels/1/permissions/member/2", It.IsAny<IEnumerable<KeyValuePair<string, string>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<DiscordPermissionsData>.FromError(null, error));
        var restChannel = new DiscordRestChannel(httpClient.Object);

        // Act
        var result = await restChannel.GetChannelMemberPermissionsAsync(1, 2);

        // Assert
        result.IsSuccessful.ShouldBeFalse();
        result.Entity.ShouldBeNull();
        result.ErrorResult.ShouldBe(error);
    }

    [TestCase(true, "True")]
    [TestCase(false, "False")]
    public async Task GetChannelRolePermissionsAsync_should_return_the_permissions(bool isImplicit, string expectedQuery)
    {
        // Arrange
        var data = new DiscordPermissionsData { Permissions = DiscordPermission.ViewChannel | DiscordPermission.PinMessages };
        var expectedQueries = new List<KeyValuePair<string, string>> { new("implicit", expectedQuery) };
        var httpClient = new Mock<IDiscordHttpClient>(MockBehavior.Strict);
        httpClient
            .Setup(x => x.GetAsync<DiscordPermissionsData>("channels/1/permissions/role/2", expectedQueries, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<DiscordPermissionsData>.FromSuccess(data));
        var restChannel = new DiscordRestChannel(httpClient.Object);

        // Act
        var result = await restChannel.GetChannelRolePermissionsAsync(1, 2, isImplicit);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldBe(DiscordPermission.ViewChannel | DiscordPermission.PinMessages);
    }

    [Test]
    public async Task GetChannelRolePermissionsAsync_should_return_null_when_the_request_failed()
    {
        // Arrange
        var error = new ErrorResult("Missing access");
        var httpClient = new Mock<IDiscordHttpClient>(MockBehavior.Strict);
        httpClient
            .Setup(x => x.GetAsync<DiscordPermissionsData>("channels/1/permissions/role/2", It.IsAny<IEnumerable<KeyValuePair<string, string>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<DiscordPermissionsData>.FromError(null, error));
        var restChannel = new DiscordRestChannel(httpClient.Object);

        // Act
        var result = await restChannel.GetChannelRolePermissionsAsync(1, 2);

        // Assert
        result.IsSuccessful.ShouldBeFalse();
        result.Entity.ShouldBeNull();
        result.ErrorResult.ShouldBe(error);
    }
}