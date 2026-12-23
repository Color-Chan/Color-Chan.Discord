using System;
using System.Collections.Generic;
using System.Linq;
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

    [TestCase("name:123", "name%3A123")]
    [TestCase("🔥", "%F0%9F%94%A5")]
    [TestCase("a/b", "a%2Fb")]
    [TestCase("a?b", "a%3Fb")]
    [TestCase("a#b", "a%23b")]
    [TestCase("..%2Fx", "..%252Fx")]
    [TestCase("../../../../../channels/9?x=", "..%2F..%2F..%2F..%2F..%2Fchannels%2F9%3Fx%3D")]
    public async Task Reaction_methods_should_keep_the_emoji_in_its_own_path_segment(string emoji, string encodedEmoji)
    {
        // Arrange
        var httpClient = new Mock<IDiscordHttpClient>();
        var restChannel = new DiscordRestChannel(httpClient.Object);

        // Act
        await restChannel.CreateReactionAsync(1, 2, emoji);
        await restChannel.DeleteOwnReactionAsync(1, 2, emoji);
        await restChannel.DeleteUserReactionAsync(1, 2, emoji, 3);
        await restChannel.DeleteAllReactionAsync(1, 2, emoji);

        // Assert
        var paths = httpClient.Invocations.Select(x => new Uri(new Uri("https://localhost/api/v10/"), x.Arguments.OfType<string>().First()).PathAndQuery);
        var reactions = $"/api/v10/channels/1/messages/2/reactions/{encodedEmoji}";
        paths.ShouldBe([$"{reactions}/@me", $"{reactions}/@me", $"{reactions}/3", reactions]);
    }

    [TestCase("")]
    [TestCase(".")]
    [TestCase("..")]
    public async Task Reaction_methods_should_reject_an_emoji_that_changes_the_path(string emoji)
    {
        // Arrange
        var httpClient = new Mock<IDiscordHttpClient>();
        var restChannel = new DiscordRestChannel(httpClient.Object);

        // Act & Assert
        await Should.ThrowAsync<ArgumentException>(() => restChannel.CreateReactionAsync(1, 2, emoji));
        await Should.ThrowAsync<ArgumentException>(() => restChannel.DeleteOwnReactionAsync(1, 2, emoji));
        await Should.ThrowAsync<ArgumentException>(() => restChannel.DeleteUserReactionAsync(1, 2, emoji, 3));
        await Should.ThrowAsync<ArgumentException>(() => restChannel.DeleteAllReactionAsync(1, 2, emoji));
        httpClient.Invocations.ShouldBeEmpty();
    }
}