using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;
using Color_Chan.Discord.Core.Common.API.Params.Guild;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Results;
using Color_Chan.Discord.Rest.API.Rest;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Rest.Tests.API.Rest;

[TestFixture]
public class DiscordRestGuildTests
{
    [Test]
    public async Task GetGuildPreviewAsync_should_request_the_preview_endpoint()
    {
        // Arrange
        var data = new DiscordGuildPreviewData
        {
            Id = 1,
            Name = "name",
            Features = new List<DiscordGuildFeature> { DiscordGuildFeature.Discoverable }
        };
        var httpClient = new Mock<IDiscordHttpClient>(MockBehavior.Strict);
        httpClient
            .Setup(x => x.GetAsync<DiscordGuildPreviewData>("guilds/1/preview", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<DiscordGuildPreviewData>.FromSuccess(data));
        var restGuild = new DiscordRestGuild(httpClient.Object);

        // Act
        var result = await restGuild.GetGuildPreviewAsync(1);

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldNotBeNull();
        result.Entity.Id.ShouldBe(1ul);
        result.Entity.Features.ShouldBe(new[] { DiscordGuildFeature.Discoverable });
    }

    [Test]
    public async Task ModifyCurrentMemberAsync_should_return_the_updated_member()
    {
        // Arrange
        var modifyCurrentMember = new DiscordModifyCurrentMember { Nick = "new" };
        var httpClient = new Mock<IDiscordHttpClient>(MockBehavior.Strict);
        httpClient
            .Setup(x => x.PatchAsync<DiscordGuildMemberData, DiscordModifyCurrentMember>("guilds/1/members/@me", modifyCurrentMember, "reason", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<DiscordGuildMemberData>.FromSuccess(new DiscordGuildMemberData { NickName = "new" }));
        var restGuild = new DiscordRestGuild(httpClient.Object);

        // Act
        var result = await restGuild.ModifyCurrentMemberAsync(1, modifyCurrentMember, "reason");

        // Assert
        result.IsSuccessful.ShouldBeTrue();
        result.Entity.ShouldNotBeNull();
        result.Entity.NickName.ShouldBe("new");
    }
}