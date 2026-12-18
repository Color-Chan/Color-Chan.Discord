using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models.Select;
using Color_Chan.Discord.Rest.Models.Select;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class StringSelectComponentBuilderTests
{
    private static IDiscordSelectOption[] CreateOptions(int count)
    {
        return Enumerable.Range(0, count).Select(i => (IDiscordSelectOption)new DiscordSelectOption($"Option {i}", $"value-{i}")).ToArray();
    }

    private static StringSelectComponentBuilder CreateValidBuilder(int optionCount = 3)
    {
        return new StringSelectComponentBuilder().WithCustomId("colors").WithOptions(CreateOptions(optionCount));
    }

    [Test]
    public void Should_build_string_select()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder()
            .WithId(7)
            .WithCustomId("colors")
            .WithPlaceholder("Pick a color")
            .WithMinValues(1)
            .WithMaxValues(2)
            .WithRequired(true)
            .WithDisabled(false)
            .AddOption(new DiscordSelectOption("Red", "red"))
            .AddOption(new SelectOptionBuilder().WithLabel("Blue").WithValue("blue").WithDefault(true));

        // Act
        var component = builder.Build();

        // Assert
        component.Id.ShouldBe(7);
        component.Type.ShouldBe(DiscordComponentType.StringSelect);
        component.CustomId.ShouldBe("colors");
        component.Placeholder.ShouldBe("Pick a color");
        component.MinValues.ShouldBe(1);
        component.MaxValues.ShouldBe(2);
        component.Required.ShouldBe(true);
        component.Disabled.ShouldBe(false);
        var options = component.SelectOptions.ShouldNotBeNull();
        options.Select(option => option.Value).ShouldBe(new[] { "red", "blue" });
        options[1].Default.ShouldBe(true);
    }

    [Test]
    public void Should_leave_optional_fields_unset()
    {
        // Arrange
        var builder = CreateValidBuilder();

        // Act
        var component = builder.Build();

        // Assert
        component.Placeholder.ShouldBeNull();
        component.MinValues.ShouldBeNull();
        component.MaxValues.ShouldBeNull();
        component.Required.ShouldBeNull();
        component.Disabled.ShouldBeNull();
    }

    [Test]
    public void Should_replace_options_with_with_options()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder()
            .WithCustomId("colors")
            .AddOption(new DiscordSelectOption("Red", "red"))
            .WithOptions(CreateOptions(2));

        // Act
        var component = builder.Build();

        // Assert
        component.SelectOptions.ShouldNotBeNull().Select(option => option.Value).ShouldBe(new[] { "value-0", "value-1" });
    }

    [Test]
    public void Should_allow_zero_min_values_when_not_required()
    {
        // Arrange
        var builder = CreateValidBuilder().WithMinValues(0).WithRequired(false);

        // Act
        var component = builder.Build();

        // Assert
        component.MinValues.ShouldBe(0);
    }

    [Test]
    public void Should_accept_max_limits()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder()
            .WithCustomId(new string('a', 100))
            .WithPlaceholder(new string('b', 150))
            .WithOptions(CreateOptions(25))
            .WithMinValues(25)
            .WithMaxValues(25);

        // Act
        var component = builder.Build();

        // Assert
        component.SelectOptions.ShouldNotBeNull().Count.ShouldBe(25);
        component.MinValues.ShouldBe(25);
        component.MaxValues.ShouldBe(25);
    }

    [Test]
    public void Should_serialize_to_discord_json()
    {
        // Arrange
        var component = CreateValidBuilder(2).WithPlaceholder("Pick").WithMinValues(1).WithMaxValues(2).Build();
        var options = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

        // Act
        var json = JsonSerializer.Serialize(component.ToDataModel(), options);

        // Assert
        json.ShouldContain("\"type\":3");
        json.ShouldContain("\"custom_id\":\"colors\"");
        json.ShouldContain("\"options\":[{");
        json.ShouldContain("\"label\":\"Option 0\"");
        json.ShouldContain("\"value\":\"value-1\"");
        json.ShouldContain("\"placeholder\":\"Pick\"");
        json.ShouldContain("\"min_values\":1");
        json.ShouldContain("\"max_values\":2");
        json.ShouldNotContain("\"required\"");
        json.ShouldNotContain("\"disabled\"");
    }

    [Test]
    public void Should_throw_for_empty_custom_id()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithCustomId(string.Empty));
    }

    [Test]
    public void Should_throw_for_too_long_custom_id()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithCustomId(new string('a', 101)));
    }

    [Test]
    public void Should_throw_for_too_long_placeholder()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithPlaceholder(new string('a', 151)));
    }

    [TestCase(-1)]
    [TestCase(26)]
    public void Should_throw_for_out_of_range_min_values(int minValues)
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithMinValues(minValues));
    }

    [TestCase(0)]
    [TestCase(26)]
    public void Should_throw_for_out_of_range_max_values(int maxValues)
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithMaxValues(maxValues));
    }

    [Test]
    public void Should_throw_when_adding_too_many_options()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder().WithOptions(CreateOptions(25));

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.AddOption(new DiscordSelectOption("Extra", "extra")));
    }

    [Test]
    public void Should_throw_when_adding_too_many_option_builders()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder().WithOptions(CreateOptions(25));
        var optionBuilder = new SelectOptionBuilder().WithLabel("Extra").WithValue("extra");

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.AddOption(optionBuilder));
    }

    [Test]
    public void Should_throw_when_setting_too_many_options()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithOptions(CreateOptions(26)));
    }

    [Test]
    public void Should_throw_when_custom_id_is_not_set()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder().WithOptions(CreateOptions(1));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_there_are_no_options()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder().WithCustomId("colors");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_min_values_is_larger_than_max_values()
    {
        // Arrange
        var builder = CreateValidBuilder().WithMinValues(3).WithMaxValues(2);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_min_values_is_larger_than_default_max_values()
    {
        // Arrange
        var builder = CreateValidBuilder().WithMinValues(2);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_max_values_is_larger_than_option_count()
    {
        // Arrange
        var builder = CreateValidBuilder(2).WithMaxValues(3);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_allow_zero_min_values_when_required_is_not_set()
    {
        // Arrange
        var builder = CreateValidBuilder().WithMinValues(0);

        // Act
        var component = builder.Build();

        // Assert
        component.MinValues.ShouldBe(0);
        component.Required.ShouldBeNull();
    }

    [Test]
    public void Should_throw_for_zero_min_values_when_required()
    {
        // Arrange
        var builder = CreateValidBuilder().WithMinValues(0).WithRequired(true);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_more_defaults_than_max_values()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder()
            .WithCustomId("colors")
            .AddOption(new DiscordSelectOption("Red", "red") { Default = true })
            .AddOption(new DiscordSelectOption("Blue", "blue") { Default = true });

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_allow_defaults_up_to_max_values()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder()
            .WithCustomId("colors")
            .WithMaxValues(2)
            .AddOption(new DiscordSelectOption("Red", "red") { Default = true })
            .AddOption(new DiscordSelectOption("Blue", "blue") { Default = true });

        // Act
        var component = builder.Build();

        // Assert
        component.SelectOptions.ShouldNotBeNull().Count(option => option.Default == true).ShouldBe(2);
    }

    [Test]
    public void Should_throw_for_duplicate_option_values()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder()
            .WithCustomId("colors")
            .AddOption(new DiscordSelectOption("Red", "color"))
            .AddOption(new DiscordSelectOption("Blue", "color"));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_be_accepted_by_action_row()
    {
        // Arrange
        var actionRow = new ActionRowComponentBuilder().WithSubComponent(CreateValidBuilder());

        // Act
        var component = actionRow.Build();

        // Assert
        component.ChildComponents.ShouldNotBeNull().Single().Type.ShouldBe(DiscordComponentType.StringSelect);
    }

    [TestCase("", "value")]
    [TestCase("label", "")]
    public void Should_throw_when_adding_option_with_empty_label_or_value(string label, string value)
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.AddOption(new DiscordSelectOption(label, value)));
    }

    [Test]
    public void Should_throw_when_adding_option_with_too_long_label()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.AddOption(new DiscordSelectOption(new string('a', 101), "value")));
    }

    [Test]
    public void Should_throw_when_adding_option_with_too_long_description()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();
        var option = new DiscordSelectOption("label", "value") { Description = new string('a', 101) };

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.AddOption(option));
    }

    [Test]
    public void Should_throw_when_options_contain_null()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();
        // A new array holds null elements until they are set.
        var options = new IDiscordSelectOption[1];

        // Act & Assert
        Should.Throw<ArgumentNullException>(() => builder.WithOptions(options));
    }

    [Test]
    public void Should_throw_when_options_contain_too_long_value()
    {
        // Arrange
        var builder = new StringSelectComponentBuilder();
        IDiscordSelectOption[] options = [new DiscordSelectOption("label", new string('a', 101))];

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.WithOptions(options));
    }
}