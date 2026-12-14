using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Extensions;
using Color_Chan.Discord.Parsers;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Tests.Parsers;

[TestFixture]
public class DiscordInteractionParserTests
{
    [Test]
    public async Task Should_Parse_Interaction()
    {
        // Arrange
        var jsonOptions = Options.Create(new JsonSerializerOptions().RegisterJsonOptions());
        var parser = new DiscordInteractionParser(jsonOptions);
        var filestream = new FileStream("Parsers/TestData/testRequest.json", FileMode.Open);

        // Act
        var result = await parser.ParseInteractionAsync(filestream);

        // Assert
        result.ShouldNotBeNull();
    }

    [Test]
    public async Task Should_Parse_String_Select_Values()
    {
        // Arrange
        var jsonOptions = Options.Create(new JsonSerializerOptions().RegisterJsonOptions());
        var parser = new DiscordInteractionParser(jsonOptions);
        await using var filestream = new FileStream("Parsers/TestData/stringSelectRequest.json", FileMode.Open);

        // Act
        var result = await parser.ParseInteractionAsync(filestream);

        // Assert
        result.Data.ShouldNotBeNull();
        result.Data!.CustomId.ShouldBe("favourite_colours");
        result.Data.Values.ShouldBe(new[] { "red", "blue" }, ignoreOrder: true);
    }

    [Test]
    public void Should_serialize_response_to_same_utf8_json_as_string()
    {
        // Arrange
        var jsonOptions = Options.Create(new JsonSerializerOptions().RegisterJsonOptions());
        var parser = new DiscordInteractionParser(jsonOptions);
        var response = new DiscordInteractionResponseData
        {
            Type = DiscordInteractionCallbackType.ChannelMessageWithSource,
            Data = new DiscordInteractionCallbackData { Content = "héllo wörld 👋" }
        };

        // Act
        var utf8 = parser.SerializeInteractionToUtf8(response);

        // Assert
        utf8.ShouldBe(Encoding.UTF8.GetBytes(parser.SerializeInteraction(response)));
    }
}