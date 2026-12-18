using System;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Select;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class UserSelectComponentBuilderTests
{
    [Test]
    public void Should_build_user_select()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder()
            .WithId(5)
            .WithCustomId("users")
            .WithPlaceholder("Pick some users")
            .WithMinValues(1)
            .WithMaxValues(3)
            .WithRequired(true)
            .WithDisabled(true)
            .AddDefaultUser(123)
            .AddDefaultUser(456);

        // Act
        var component = builder.Build();

        // Assert
        component.Id.ShouldBe(5);
        component.Type.ShouldBe(DiscordComponentType.UserSelect);
        component.CustomId.ShouldBe("users");
        component.Placeholder.ShouldBe("Pick some users");
        component.MinValues.ShouldBe(1);
        component.MaxValues.ShouldBe(3);
        component.Required.ShouldBe(true);
        component.Disabled.ShouldBe(true);
        var defaultValues = component.DefaultValues.ShouldNotBeNull();
        defaultValues.Count.ShouldBe(2);
        defaultValues[0].Id.ShouldBe(123UL);
        defaultValues[0].Type.ShouldBe(DiscordSelectDefaultValueType.User);
        defaultValues[1].Id.ShouldBe(456UL);
        defaultValues[1].Type.ShouldBe(DiscordSelectDefaultValueType.User);
    }

    [Test]
    public void Should_leave_optional_fields_unset()
    {
        // Act
        var component = new UserSelectComponentBuilder().WithCustomId("users").Build();

        // Assert
        component.Id.ShouldBeNull();
        component.Placeholder.ShouldBeNull();
        component.MinValues.ShouldBeNull();
        component.MaxValues.ShouldBeNull();
        component.Required.ShouldBeNull();
        component.Disabled.ShouldBeNull();
        component.DefaultValues.ShouldBeNull();
    }

    [Test]
    public void Should_map_to_data_model()
    {
        // Arrange
        var component = new UserSelectComponentBuilder().WithCustomId("users").AddDefaultUser(123).Build();

        // Act
        var data = component.ToDataModel();

        // Assert
        data.Type.ShouldBe(DiscordComponentType.UserSelect);
        data.CustomId.ShouldBe("users");
        var defaultValue = data.DefaultValues.ShouldNotBeNull().ShouldHaveSingleItem();
        defaultValue.Id.ShouldBe(123UL);
        defaultValue.Type.ShouldBe(DiscordSelectDefaultValueType.User);
    }

    [Test]
    public void Should_allow_max_custom_id_length()
    {
        // Act
        var component = new UserSelectComponentBuilder().WithCustomId(new string('a', 100)).Build();

        // Assert
        component.CustomId.ShouldNotBeNull().Length.ShouldBe(100);
    }

    [TestCase("")]
    [TestCase(null)]
    public void Should_throw_for_empty_custom_id(string? customId)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new UserSelectComponentBuilder().WithCustomId(customId!));
    }

    [Test]
    public void Should_throw_for_too_long_custom_id()
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new UserSelectComponentBuilder().WithCustomId(new string('a', 101)));
    }

    [Test]
    public void Should_allow_max_placeholder_length()
    {
        // Act
        var component = new UserSelectComponentBuilder().WithCustomId("users").WithPlaceholder(new string('a', 150)).Build();

        // Assert
        component.Placeholder.ShouldNotBeNull().Length.ShouldBe(150);
    }

    [Test]
    public void Should_throw_for_too_long_placeholder()
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new UserSelectComponentBuilder().WithPlaceholder(new string('a', 151)));
    }

    [Test]
    public void Should_throw_for_null_placeholder()
    {
        // Act & Assert
        Should.Throw<ArgumentNullException>(() => new UserSelectComponentBuilder().WithPlaceholder(null!));
    }

    [TestCase(0)]
    [TestCase(25)]
    public void Should_allow_min_values_boundaries(int minValues)
    {
        // Act
        var component = new UserSelectComponentBuilder()
            .WithCustomId("users")
            .WithMinValues(minValues)
            .WithMaxValues(25)
            .Build();

        // Assert
        component.MinValues.ShouldBe(minValues);
    }

    [TestCase(-1)]
    [TestCase(26)]
    public void Should_throw_for_min_values_out_of_range(int minValues)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new UserSelectComponentBuilder().WithMinValues(minValues));
    }

    [TestCase(1)]
    [TestCase(25)]
    public void Should_allow_max_values_boundaries(int maxValues)
    {
        // Act
        var component = new UserSelectComponentBuilder().WithCustomId("users").WithMaxValues(maxValues).Build();

        // Assert
        component.MaxValues.ShouldBe(maxValues);
    }

    [TestCase(0)]
    [TestCase(26)]
    public void Should_throw_for_max_values_out_of_range(int maxValues)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new UserSelectComponentBuilder().WithMaxValues(maxValues));
    }

    [Test]
    public void Should_allow_25_default_users()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder().WithCustomId("users").WithMaxValues(25);
        for (ulong userId = 1; userId <= 25; userId++)
        {
            builder.AddDefaultUser(userId);
        }

        // Act
        var component = builder.Build();

        // Assert
        component.DefaultValues.ShouldNotBeNull().Count.ShouldBe(25);
    }

    [Test]
    public void Should_throw_for_more_than_25_default_users()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder();
        for (ulong userId = 1; userId <= 25; userId++)
        {
            builder.AddDefaultUser(userId);
        }

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.AddDefaultUser(26));
    }

    [Test]
    public void Should_throw_for_duplicate_default_user()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder().AddDefaultUser(1);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.AddDefaultUser(1));
    }

    [Test]
    public void Should_throw_when_custom_id_is_not_set()
    {
        // Act & Assert
        Should.Throw<ArgumentException>(() => new UserSelectComponentBuilder().Build());
    }

    [Test]
    public void Should_throw_when_min_values_is_larger_than_max_values()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder().WithCustomId("users").WithMinValues(3).WithMaxValues(2);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_min_values_is_larger_than_default_max_values()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder().WithCustomId("users").WithMinValues(2);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_allow_zero_min_values_when_required_is_not_set()
    {
        // Act
        var component = new UserSelectComponentBuilder().WithCustomId("users").WithMinValues(0).Build();

        // Assert
        component.MinValues.ShouldBe(0);
        component.Required.ShouldBeNull();
    }

    [Test]
    public void Should_allow_zero_min_values_when_not_required()
    {
        // Act
        var component = new UserSelectComponentBuilder().WithCustomId("users").WithMinValues(0).WithRequired(false).Build();

        // Assert
        component.MinValues.ShouldBe(0);
        component.Required.ShouldBe(false);
    }

    [Test]
    public void Should_throw_when_min_values_is_zero_and_required()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder().WithCustomId("users").WithMinValues(0).WithRequired(true);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_default_users_exceed_default_max_values()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder().WithCustomId("users").AddDefaultUser(1).AddDefaultUser(2);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_default_users_exceed_max_values()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder()
            .WithCustomId("users")
            .WithMaxValues(2)
            .AddDefaultUser(1)
            .AddDefaultUser(2)
            .AddDefaultUser(3);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_default_users_are_less_than_min_values()
    {
        // Arrange
        var builder = new UserSelectComponentBuilder()
            .WithCustomId("users")
            .WithMinValues(2)
            .WithMaxValues(3)
            .AddDefaultUser(1);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_allow_no_default_users_when_min_values_is_set()
    {
        // Act
        var component = new UserSelectComponentBuilder().WithCustomId("users").WithMinValues(2).WithMaxValues(3).Build();

        // Assert
        component.DefaultValues.ShouldBeNull();
    }

    [Test]
    public void Should_be_accepted_by_action_row()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder().WithSubComponent(new UserSelectComponentBuilder().WithCustomId("users"));

        // Act
        var component = builder.Build();

        // Assert
        component.ChildComponents.ShouldNotBeNull().ShouldHaveSingleItem().Type.ShouldBe(DiscordComponentType.UserSelect);
    }
}