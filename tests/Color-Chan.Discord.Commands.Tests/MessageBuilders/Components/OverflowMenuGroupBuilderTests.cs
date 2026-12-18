using System;
using System.Linq;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Rest.Models;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class OverflowMenuGroupBuilderTests
{
    private static IComponentBuilder CreateItem(string customId, DiscordComponentType type = DiscordComponentType.MenuActionItem)
    {
        var itemBuilder = new Mock<IComponentBuilder>();
        itemBuilder.Setup(builder => builder.Build()).Returns(new DiscordComponent { Type = type, CustomId = customId, Label = customId });
        return itemBuilder.Object;
    }

    [Test]
    public void Should_build_group()
    {
        // Arrange
        var builder = new OverflowMenuGroupBuilder()
                      .WithLabel("Actions")
                      .WithItem(CreateItem("edit"))
                      .WithItem(CreateItem("delete"));

        // Act
        var group = builder.Build();

        // Assert
        group.Label.ShouldBe("Actions");
        group.Components.Select(component => component.CustomId).ShouldBe(["edit", "delete"]);
    }

    [Test]
    public void Should_build_group_without_label()
    {
        // Arrange
        var builder = new OverflowMenuGroupBuilder().WithItem(CreateItem("edit"));

        // Act
        var group = builder.Build();

        // Assert
        group.Label.ShouldBeNull();
        group.Components.Count().ShouldBe(1);
    }

    [TestCase(1)]
    [TestCase(80)]
    public void Should_accept_label_at_length_limits(int length)
    {
        // Arrange
        var label = new string('a', length);
        var builder = new OverflowMenuGroupBuilder().WithItem(CreateItem("edit"));

        // Act
        var group = builder.WithLabel(label).Build();

        // Assert
        group.Label.ShouldBe(label);
    }

    [TestCase(0)]
    [TestCase(81)]
    public void Should_throw_when_label_is_invalid(int length)
    {
        // Arrange
        var builder = new OverflowMenuGroupBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithLabel(new string('a', length)));
    }

    [Test]
    public void Should_accept_eight_items()
    {
        // Arrange
        var builder = new OverflowMenuGroupBuilder();
        for (var i = 0; i < 8; i++)
        {
            builder.WithItem(CreateItem($"item-{i}"));
        }

        // Act
        var group = builder.Build();

        // Assert
        group.Components.Count().ShouldBe(8);
    }

    [Test]
    public void Should_throw_when_adding_ninth_item()
    {
        // Arrange
        var builder = new OverflowMenuGroupBuilder();
        for (var i = 0; i < 8; i++)
        {
            builder.WithItem(CreateItem($"item-{i}"));
        }

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithItem(CreateItem("item-8")));
    }

    [Test]
    public void Should_throw_when_item_is_null()
    {
        // Arrange
        var builder = new OverflowMenuGroupBuilder();

        // Act & Assert
        Should.Throw<ArgumentNullException>(() => builder.WithItem(null!));
    }

    [Test]
    public void Should_throw_when_group_has_no_items()
    {
        // Arrange
        var builder = new OverflowMenuGroupBuilder().WithLabel("Actions");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [TestCase(DiscordComponentType.Button)]
    [TestCase(DiscordComponentType.StringSelect)]
    [TestCase(DiscordComponentType.OverflowMenu)]
    public void Should_throw_when_item_is_not_a_menu_action_item(DiscordComponentType type)
    {
        // Arrange
        var builder = new OverflowMenuGroupBuilder()
                      .WithItem(CreateItem("edit"))
                      .WithItem(CreateItem("other", type));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }
}
