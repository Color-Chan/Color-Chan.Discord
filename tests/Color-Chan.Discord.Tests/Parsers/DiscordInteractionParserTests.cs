using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Color_Chan.Discord.Core.Extensions;
using Color_Chan.Discord.Parsers;
using FluentAssertions;
using Microsoft.Extensions.Options;
using NUnit.Framework;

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
        result.Should().NotBeNull();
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
        result.Data.Should().NotBeNull();
        result.Data!.CustomId.Should().Be("favourite_colours");
        result.Data.Values.Should().BeEquivalentTo("red", "blue");
    }
}