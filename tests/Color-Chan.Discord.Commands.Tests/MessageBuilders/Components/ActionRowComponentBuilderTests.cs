using System;
using System.Linq;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Rest.Models.Select;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class ActionRowComponentBuilderTests
{
    private static ButtonComponentBuilder CreateButton(string customId)
    {
        return new ButtonComponentBuilder().WithCustomId(customId).WithLabel(customId).WithStyle(DiscordButtonStyle.Primary);
    }

    private static OverflowMenuComponentBuilder CreateOverflowMenu(string customId)
    {
        var itemBuilder = new MenuActionItemComponentBuilder().WithCustomId(customId).WithLabel(customId);
        return new OverflowMenuComponentBuilder().WithGroup(new OverflowMenuGroupBuilder().WithItem(itemBuilder));
    }

    private static StringSelectComponentBuilder CreateStringSelect()
    {
        return new StringSelectComponentBuilder()
            .WithCustomId("select")
            .WithOptions([new DiscordSelectOption("A", "a"), new DiscordSelectOption("B", "b")]);
    }

    [Test]
    public void Should_build_action_row_with_buttons_and_overflow_menus()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder()
            .WithSubComponent(CreateButton("one"))
            .WithSubComponent(CreateOverflowMenu("menu"))
            .WithSubComponent(CreateButton("two"));

        // Act
        var component = builder.Build();

        // Assert
        component.Type.ShouldBe(DiscordComponentType.ActionRow);
        component.ChildComponents.ShouldNotBeNull()
            .Select(child => child.Type)
            .ShouldBe([DiscordComponentType.Button, DiscordComponentType.OverflowMenu, DiscordComponentType.Button]);
    }

    [TestCase(5, 0)]
    [TestCase(0, 5)]
    [TestCase(3, 2)]
    public void Should_accept_five_buttons_and_overflow_menus_combined(int buttonCount, int menuCount)
    {
        // Arrange
        var builder = new ActionRowComponentBuilder();
        for (var i = 0; i < buttonCount; i++)
        {
            builder.WithSubComponent(CreateButton($"button-{i}"));
        }

        for (var i = 0; i < menuCount; i++)
        {
            builder.WithSubComponent(CreateOverflowMenu($"menu-{i}"));
        }

        // Act
        var component = builder.Build();

        // Assert
        component.ChildComponents.ShouldNotBeNull().Count().ShouldBe(5);
    }

    [TestCase(6, 0)]
    [TestCase(0, 6)]
    [TestCase(3, 3)]
    public void Should_throw_when_more_than_five_buttons_and_overflow_menus(int buttonCount, int menuCount)
    {
        // Arrange
        var builder = new ActionRowComponentBuilder();
        for (var i = 0; i < buttonCount; i++)
        {
            builder.WithSubComponent(CreateButton($"button-{i}"));
        }

        for (var i = 0; i < menuCount; i++)
        {
            builder.WithSubComponent(CreateOverflowMenu($"menu-{i}"));
        }

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.Build());
    }

    [Test]
    public void Should_accept_single_select()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder().WithSubComponent(CreateStringSelect());

        // Act
        var component = builder.Build();

        // Assert
        component.ChildComponents.ShouldNotBeNull().Single().Type.ShouldBe(DiscordComponentType.StringSelect);
    }

    [Test]
    public void Should_throw_when_select_is_combined_with_overflow_menu()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder()
            .WithSubComponent(CreateStringSelect())
            .WithSubComponent(CreateOverflowMenu("menu"));

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_select_is_combined_with_button()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder()
            .WithSubComponent(CreateButton("button"))
            .WithSubComponent(CreateStringSelect());

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_two_selects_are_combined()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder()
            .WithSubComponent(CreateStringSelect())
            .WithSubComponent(CreateStringSelect());

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_other_component_is_combined_with_button()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder()
            .WithSubComponent(CreateButton("button"))
            .WithSubComponent(new TextDisplayComponentBuilder().WithContent("text"));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_action_row_only_contains_menu_action_items()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder()
            .WithSubComponent(new MenuActionItemComponentBuilder().WithCustomId("a").WithLabel("A"));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build()).Message.ShouldContain("MenuActionItem");
    }

    [Test]
    public void Should_throw_when_action_row_only_contains_a_text_display()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder()
            .WithSubComponent(new TextDisplayComponentBuilder().WithContent("text"));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build()).Message.ShouldContain("TextDisplay");
    }

    [Test]
    public void Should_build_action_row_with_text_input()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder()
            .WithSubComponent(new TextInputComponentBuilder().WithCustomId("name").WithStyle(DiscordTextInputStyle.Short));

        // Act
        var component = builder.Build();

        // Assert
        component.ChildComponents.ShouldNotBeNull().Single().Type.ShouldBe(DiscordComponentType.TextInput);
    }
}