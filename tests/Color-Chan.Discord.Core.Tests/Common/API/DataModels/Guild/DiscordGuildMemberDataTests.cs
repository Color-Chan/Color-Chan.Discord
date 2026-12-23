using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels.Guild;

[TestFixture]
public class DiscordGuildMemberDataTests : JsonTestBase<DiscordGuildMemberData>
{
    [Test]
    public void Should_read_guest_without_joined_at()
    {
        // Act
        var member = JsonSerializer.Deserialize<DiscordGuildMemberData>("""{ "joined_at": null }""", JsonOptions);

        // Assert
        member.ShouldNotBeNull().JoinedAt.ShouldBeNull();
    }
}