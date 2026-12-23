using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels.Message;

[TestFixture]
public class DiscordMessageDataTests : JsonTestBase<DiscordMessageData>
{
    [Test]
    public void Should_read_flags()
    {
        // Act
        var message = Deserialize("""{ "id": "1", "flags": 64 }""");

        // Assert
        message.Flags.ShouldBe(DiscordMessageFlags.Ephemeral);
    }

    [Test]
    public void Should_read_application()
    {
        // Act
        var message = Deserialize("""{ "id": "1", "application": { "id": "2", "name": "app" } }""");

        // Assert
        message.Application.ShouldNotBeNull().Id.ShouldBe(2UL);
    }

    private DiscordMessageData Deserialize(string json)
    {
        return JsonSerializer.Deserialize<DiscordMessageData>(json, JsonOptions).ShouldNotBeNull();
    }
}