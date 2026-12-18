using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models.Select;
using Color_Chan.Discord.Rest.Models;
using Color_Chan.Discord.Rest.Models.Select;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class RadioGroupComponentBuilderTests
{
    private static IDiscordSelectOption[] CreateOptions(int count)
    {
        return Enumerable.Range(0, count)
            .Select(index => (IDiscordSelectOption)new DiscordSelectOption($"Option {index}", $"option-{index}"))
            .ToArray();
    }

    [Test]
    public void Should_build_radio_group()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder()
            .WithId(3)
            .WithCustomId("size")
            .AddOption(new GroupOptionBuilder().WithValue("small").WithLabel("Small").WithDescription("A small size"))
            .AddOption(new DiscordSelectOption("Large", "large") { Default = true })
            .WithRequired(false);

        // Act
        var component = builder.Build();

        // Assert
        component.Id.ShouldBe(3);
        component.Type.ShouldBe(DiscordComponentType.RadioGroup);
        component.CustomId.ShouldBe("size");
        component.Required.ShouldBe(false);
        var options = component.SelectOptions.ShouldNotBeNull();
        options.Count.ShouldBe(2);
        options[0].Value.ShouldBe("small");
        options[0].Description.ShouldBe("A small size");
        options[1].Value.ShouldBe("large");
        options[1].Default.ShouldBe(true);
    }

    [Test]
    public void Should_leave_required_unset()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder().WithCustomId("size").WithOptions(CreateOptions(2));

        // Act
        var component = builder.Build();

        // Assert
        component.Required.ShouldBeNull();
    }

    [Test]
    public void Should_replace_options()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder()
            .WithCustomId("size")
            .AddOption(new DiscordSelectOption("Old", "old"))
            .WithOptions(CreateOptions(3));

        // Act
        var component = builder.Build();

        // Assert
        component.SelectOptions.ShouldNotBeNull().Select(option => option.Value).ShouldBe(["option-0", "option-1", "option-2"]);
    }

    [Test]
    public void Should_accept_ten_options()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder().WithCustomId("size");
        foreach (var option in CreateOptions(10))
        {
            builder.AddOption(option);
        }

        // Act
        var component = builder.Build();

        // Assert
        component.SelectOptions.ShouldNotBeNull().Count.ShouldBe(10);
    }

    [Test]
    public void Should_throw_when_adding_eleventh_option()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder().WithOptions(CreateOptions(10));

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.AddOption(new DiscordSelectOption("Extra", "extra")));
    }

    [Test]
    public void Should_throw_when_setting_eleven_options()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithOptions(CreateOptions(11)));
    }

    [Test]
    public void Should_throw_for_option_with_emoji()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder();
        var option = new DiscordSelectOption("Red", "red") { Emoji = new DiscordEmoji(new DiscordEmojiData { Name = "🔴" }) };

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.AddOption(option));
    }

    [Test]
    public void Should_throw_for_option_with_too_long_label()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder();
        var option = new DiscordSelectOption(new string('a', 101), "red");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.WithOptions([option]));
    }

    [Test]
    public void Should_throw_for_empty_custom_id()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithCustomId(string.Empty));
    }

    [Test]
    public void Should_throw_for_too_long_custom_id()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithCustomId(new string('a', 101)));
    }

    [Test]
    public void Should_accept_max_length_custom_id()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder().WithCustomId(new string('a', 100)).WithOptions(CreateOptions(2));

        // Act
        var component = builder.Build();

        // Assert
        component.CustomId.ShouldNotBeNull().Length.ShouldBe(100);
    }

    [Test]
    public void Should_throw_when_custom_id_is_not_set()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder().WithOptions(CreateOptions(2));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_fewer_than_two_options()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder().WithCustomId("size").WithOptions(CreateOptions(1));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_more_than_one_option_is_default()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder()
            .WithCustomId("size")
            .AddOption(new DiscordSelectOption("Small", "small") { Default = true })
            .AddOption(new DiscordSelectOption("Large", "large") { Default = true });

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_option_values_are_not_unique()
    {
        // Arrange
        var builder = new RadioGroupComponentBuilder()
            .WithCustomId("size")
            .AddOption(new DiscordSelectOption("Small", "same"))
            .AddOption(new DiscordSelectOption("Large", "same"));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_serialize_radio_group()
    {
        // Arrange
        var jsonOptions = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
        var component = new RadioGroupComponentBuilder().WithCustomId("size").WithOptions(CreateOptions(2)).Build();

        // Act
        var json = JsonSerializer.Serialize(component.ToDataModel(), jsonOptions);

        // Assert
        json.ShouldContain("\"type\":21");
        json.ShouldContain("\"custom_id\":\"size\"");
        json.ShouldContain("\"options\":[");
        json.ShouldContain("\"value\":\"option-0\"");
        json.ShouldNotContain("\"required\"");
        json.ShouldNotContain("\"emoji\"");
    }
}
