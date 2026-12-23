using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels.Embed;
using Color_Chan.Discord.Core.Extensions;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.Converters;

[TestFixture]
public class DiscordEmbedTypeConverterTests
{
    private readonly JsonSerializerOptions _options = new JsonSerializerOptions().RegisterJsonOptions();

    [TestCase("rich", DiscordEmbedType.Rich)]
    [TestCase("image", DiscordEmbedType.Image)]
    [TestCase("video", DiscordEmbedType.Video)]
    [TestCase("gifv", DiscordEmbedType.Gif)]
    [TestCase("article", DiscordEmbedType.Article)]
    [TestCase("link", DiscordEmbedType.Link)]
    [TestCase("audio", DiscordEmbedType.Audio)]
    [TestCase("poll_result", DiscordEmbedType.PollResult)]
    [TestCase("components", DiscordEmbedType.Components)]
    public void Should_read_and_write_embed_type(string name, DiscordEmbedType type)
    {
        // Act
        var read = JsonSerializer.Deserialize<DiscordEmbedType>($"\"{name}\"", _options);
        var written = JsonSerializer.Serialize(type, _options);

        // Assert
        read.ShouldBe(type);
        written.ShouldBe($"\"{name}\"");
    }

    [Test]
    public void Should_read_new_embed_type_as_unknown()
    {
        // Act
        var embed = JsonSerializer.Deserialize<DiscordEmbedData>("""{ "type": "something_new" }""", _options);

        // Assert
        embed.ShouldNotBeNull().Type.ShouldBe(DiscordEmbedType.Unknown);
    }

    [Test]
    public void Should_write_unknown_embed_type_as_null()
    {
        // Arrange
        var embed = new DiscordEmbedData { Type = DiscordEmbedType.Unknown };

        // Act
        var json = JsonSerializer.SerializeToElement(embed, _options);

        // Assert
        json.GetProperty("type").ValueKind.ShouldBe(JsonValueKind.Null);
    }
}