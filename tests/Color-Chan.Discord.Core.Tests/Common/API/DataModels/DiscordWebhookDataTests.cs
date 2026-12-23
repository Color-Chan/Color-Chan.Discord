using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels;

[TestFixture]
public class DiscordWebhookDataTests : JsonTestBase<DiscordWebhookData>
{
    [Test]
    public void Should_read_source_guild_and_source_channel()
    {
        // Arrange
        const string json = """{ "id": "1", "type": 2, "source_guild": { "id": "2" }, "source_channel": { "id": "3" } }""";

        // Act
        var webhook = JsonSerializer.Deserialize<DiscordWebhookData>(json, JsonOptions).ShouldNotBeNull();

        // Assert
        webhook.PartialGuild.ShouldNotBeNull().Id.ShouldBe(2UL);
        webhook.PartialChannel.ShouldNotBeNull().Id.ShouldBe(3UL);
    }
}