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
public class CheckboxGroupComponentBuilderTests
{
    private static IDiscordSelectOption[] CreateOptions(int count, int defaultCount = 0)
    {
        return Enumerable.Range(0, count)
            .Select(index => (IDiscordSelectOption)new DiscordSelectOption($"Option {index}", $"option-{index}")
                {
                    Default = index < defaultCount ? true : null
                }
            )
            .ToArray();
    }

    private static CheckboxGroupComponentBuilder CreateBuilder(int optionCount)
    {
        return new CheckboxGroupComponentBuilder().WithCustomId("toppings").WithOptions(CreateOptions(optionCount));
    }

    [Test]
    public void Should_build_checkbox_group()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder()
            .WithId(4)
            .WithCustomId("toppings")
            .AddOption(new GroupOptionBuilder().WithValue("cheese").WithLabel("Cheese").WithDefault(true))
            .AddOption(new DiscordSelectOption("Ham", "ham"))
            .AddOption(new DiscordSelectOption("Olives", "olives"))
            .WithMinValues(0)
            .WithMaxValues(2)
            .WithRequired(false);

        // Act
        var component = builder.Build();

        // Assert
        component.Id.ShouldBe(4);
        component.Type.ShouldBe(DiscordComponentType.CheckboxGroup);
        component.CustomId.ShouldBe("toppings");
        component.MinValues.ShouldBe(0);
        component.MaxValues.ShouldBe(2);
        component.Required.ShouldBe(false);
        var options = component.SelectOptions.ShouldNotBeNull();
        options.Select(option => option.Value).ShouldBe(["cheese", "ham", "olives"]);
        options[0].Default.ShouldBe(true);
    }

    [Test]
    public void Should_leave_optional_fields_unset()
    {
        // Arrange
        var builder = CreateBuilder(1);

        // Act
        var component = builder.Build();

        // Assert
        component.MinValues.ShouldBeNull();
        component.MaxValues.ShouldBeNull();
        component.Required.ShouldBeNull();
    }

    [Test]
    public void Should_accept_one_option()
    {
        // Arrange
        var builder = CreateBuilder(1);

        // Act
        var component = builder.Build();

        // Assert
        component.SelectOptions.ShouldNotBeNull().Count.ShouldBe(1);
    }

    [Test]
    public void Should_accept_ten_options()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder().WithCustomId("toppings");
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
        var builder = CreateBuilder(10);

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.AddOption(new DiscordSelectOption("Extra", "extra")));
    }

    [Test]
    public void Should_throw_when_setting_eleven_options()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithOptions(CreateOptions(11)));
    }

    [Test]
    public void Should_throw_for_option_with_emoji()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder();
        var option = new DiscordSelectOption("Red", "red") { Emoji = new DiscordEmoji(new DiscordEmojiData { Name = "🔴" }) };

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.AddOption(option));
    }

    [Test]
    public void Should_throw_for_option_with_too_long_description()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder();
        var option = new DiscordSelectOption("Red", "red") { Description = new string('a', 101) };

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.AddOption(option));
    }

    [Test]
    public void Should_throw_for_empty_custom_id()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithCustomId(string.Empty));
    }

    [Test]
    public void Should_throw_for_too_long_custom_id()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithCustomId(new string('a', 101)));
    }

    [TestCase(0)]
    [TestCase(10)]
    public void Should_accept_min_values_within_range(int minValues)
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder();

        // Act & Assert
        Should.NotThrow(() => builder.WithMinValues(minValues));
    }

    [TestCase(-1)]
    [TestCase(11)]
    public void Should_throw_for_min_values_out_of_range(int minValues)
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithMinValues(minValues));
    }

    [TestCase(1)]
    [TestCase(10)]
    public void Should_accept_max_values_within_range(int maxValues)
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder();

        // Act & Assert
        Should.NotThrow(() => builder.WithMaxValues(maxValues));
    }

    [TestCase(0)]
    [TestCase(11)]
    public void Should_throw_for_max_values_out_of_range(int maxValues)
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithMaxValues(maxValues));
    }

    [Test]
    public void Should_accept_min_and_max_values_equal_to_option_count()
    {
        // Arrange
        var builder = CreateBuilder(3).WithMinValues(3).WithMaxValues(3);

        // Act
        var component = builder.Build();

        // Assert
        component.MinValues.ShouldBe(3);
        component.MaxValues.ShouldBe(3);
    }

    [Test]
    public void Should_throw_when_custom_id_is_not_set()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder().WithOptions(CreateOptions(1));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_there_are_no_options()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder().WithCustomId("toppings");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_min_values_is_larger_than_max_values()
    {
        // Arrange
        var builder = CreateBuilder(5).WithMinValues(3).WithMaxValues(2);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_max_values_is_larger_than_option_count()
    {
        // Arrange
        var builder = CreateBuilder(2).WithMaxValues(3);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_min_values_is_larger_than_option_count()
    {
        // Arrange
        var builder = CreateBuilder(2).WithMinValues(3);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_min_values_is_zero_and_required_is_not_set()
    {
        // Arrange
        var builder = CreateBuilder(2).WithMinValues(0);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_min_values_is_zero_and_required_is_true()
    {
        // Arrange
        var builder = CreateBuilder(2).WithMinValues(0).WithRequired(true);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_accept_default_options_up_to_max_values()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder()
            .WithCustomId("toppings")
            .WithOptions(CreateOptions(4, 2))
            .WithMaxValues(2);

        // Act
        var component = builder.Build();

        // Assert
        component.SelectOptions.ShouldNotBeNull().Count(option => option.Default == true).ShouldBe(2);
    }

    [Test]
    public void Should_throw_when_more_default_options_than_max_values()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder()
            .WithCustomId("toppings")
            .WithOptions(CreateOptions(4, 3))
            .WithMaxValues(2);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_option_values_are_not_unique()
    {
        // Arrange
        var builder = new CheckboxGroupComponentBuilder()
            .WithCustomId("toppings")
            .AddOption(new DiscordSelectOption("Cheese", "same"))
            .AddOption(new DiscordSelectOption("Ham", "same"));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_serialize_checkbox_group()
    {
        // Arrange
        var jsonOptions = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
        var component = CreateBuilder(2).WithMinValues(1).WithMaxValues(2).Build();

        // Act
        var json = JsonSerializer.Serialize(component.ToDataModel(), jsonOptions);

        // Assert
        json.ShouldContain("\"type\":22");
        json.ShouldContain("\"custom_id\":\"toppings\"");
        json.ShouldContain("\"options\":[");
        json.ShouldContain("\"min_values\":1");
        json.ShouldContain("\"max_values\":2");
        json.ShouldNotContain("\"required\"");
    }
}