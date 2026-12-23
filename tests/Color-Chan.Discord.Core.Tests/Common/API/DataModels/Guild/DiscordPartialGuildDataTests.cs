using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;
using Color_Chan.Discord.Core.Extensions;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels.Guild;

[TestFixture]
public class DiscordPartialGuildDataTests
{
    [Test]
    public void Should_read_current_user_permissions()
    {
        // Arrange
        var options = new JsonSerializerOptions().RegisterJsonOptions();

        // Act
        var guild = JsonSerializer.Deserialize<DiscordPartialGuildData>("""{ "id": "1", "permissions": "36953089" }""", options);

        // Assert
        guild.ShouldNotBeNull().CurrentUserPermission.ShouldBe("36953089");
    }
}