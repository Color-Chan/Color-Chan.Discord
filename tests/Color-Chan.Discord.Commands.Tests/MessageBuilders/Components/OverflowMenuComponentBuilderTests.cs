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
public class OverflowMenuComponentBuilderTests
{
    private static IComponentBuilder CreateItem(string customId)
    {
        var itemBuilder = new Mock<IComponentBuilder>();
        itemBuilder.Setup(builder => builder.Build())
                   .Returns(new DiscordComponent { Type = DiscordComponentType.MenuActionItem, CustomId = customId, Label = customId });
        return itemBuilder.Object;
    }

    private static OverflowMenuGroupBuilder CreateGroup(int itemCount, string prefix = "item")
    {
        var group = new OverflowMenuGroupBuilder();
        for (var i = 0; i < itemCount; i++)
        {
            group.WithItem(CreateItem($"{prefix}-{i}"));
        }

        return group;
    }

    [Test]
    public void Should_build_overflow_menu()
    {
        // Arrange
        var builder = new OverflowMenuComponentBuilder()
                      .WithId(3)
                      .WithGroup(new OverflowMenuGroupBuilder().WithLabel("Manage").WithItem(CreateItem("edit")))
                      .WithGroup(new OverflowMenuGroupBuilder().WithItem(CreateItem("delete")));

        // Act
        var component = builder.Build();

        // Assert
        component.Type.ShouldBe(DiscordComponentType.OverflowMenu);
        component.Id.ShouldBe(3);
        var groups = component.Groups.ShouldNotBeNull().ToList();
        groups.Count.ShouldBe(2);
        groups[0].Label.ShouldBe("Manage");
        groups[0].Components.Single().CustomId.ShouldBe("edit");
        groups[1].Label.ShouldBeNull();
        groups[1].Components.Single().CustomId.ShouldBe("delete");
    }

    [Test]
    public void Should_map_groups_to_data_model()
    {
        // Arrange
        var builder = new OverflowMenuComponentBuilder().WithGroup(new OverflowMenuGroupBuilder().WithLabel("Manage").WithItem(CreateItem("edit")));

        // Act
        var data = builder.Build().ToDataModel();

        // Assert
        data.Type.ShouldBe(DiscordComponentType.OverflowMenu);
        var group = data.Groups.ShouldNotBeNull().Single();
        group.Label.ShouldBe("Manage");
        group.Components.Single().CustomId.ShouldBe("edit");
    }

    [Test]
    public void Should_accept_eight_groups()
    {
        // Arrange
        var builder = new OverflowMenuComponentBuilder();
        for (var i = 0; i < 8; i++)
        {
            builder.WithGroup(CreateGroup(1, $"group-{i}"));
        }

        // Act
        var component = builder.Build();

        // Assert
        component.Groups.ShouldNotBeNull().Count().ShouldBe(8);
    }

    [Test]
    public void Should_throw_when_adding_ninth_group()
    {
        // Arrange
        var builder = new OverflowMenuComponentBuilder();
        for (var i = 0; i < 8; i++)
        {
            builder.WithGroup(CreateGroup(1, $"group-{i}"));
        }

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithGroup(CreateGroup(1)));
    }

    [Test]
    public void Should_throw_when_group_is_null()
    {
        // Arrange
        var builder = new OverflowMenuComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentNullException>(() => builder.WithGroup(null!));
    }

    [Test]
    public void Should_throw_when_overflow_menu_has_no_groups()
    {
        // Arrange
        var builder = new OverflowMenuComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_accept_eight_items_across_groups()
    {
        // Arrange
        var builder = new OverflowMenuComponentBuilder()
                      .WithGroup(CreateGroup(5, "a"))
                      .WithGroup(CreateGroup(3, "b"));

        // Act
        var component = builder.Build();

        // Assert
        component.Groups.ShouldNotBeNull().Sum(group => group.Components.Count()).ShouldBe(8);
    }

    [Test]
    public void Should_throw_when_more_than_eight_items_across_groups()
    {
        // Arrange
        var builder = new OverflowMenuComponentBuilder()
                      .WithGroup(CreateGroup(5, "a"))
                      .WithGroup(CreateGroup(4, "b"));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_group_is_empty()
    {
        // Arrange
        var builder = new OverflowMenuComponentBuilder()
                      .WithGroup(CreateGroup(1))
                      .WithGroup(new OverflowMenuGroupBuilder());

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }
}
