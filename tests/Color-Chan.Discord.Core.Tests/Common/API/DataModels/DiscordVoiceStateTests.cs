using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.DataModels;

[TestFixture]
public class DiscordVoiceStateTests : JsonTestBase<DiscordVoiceState>
{
    [Test]
    public void Should_read_disconnected_user()
    {
        // Arrange
        const string json = """{ "channel_id": null, "user_id": "1", "request_to_speak_timestamp": null }""";

        // Act
        var voiceState = JsonSerializer.Deserialize<DiscordVoiceState>(json, JsonOptions).ShouldNotBeNull();

        // Assert
        voiceState.ChannelId.ShouldBeNull();
        voiceState.RequestToSpeakTimestamp.ShouldBeNull();
    }
}