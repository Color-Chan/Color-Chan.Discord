using System;
using System.ComponentModel;
using System.Linq;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class CollapsibleComponentBuilderTests
{
    private static CollapsibleItemBuilder CreateItem(string label)
    {
        return new CollapsibleItemBuilder()
            .WithLabel(label)
            .WithComponent(new TextDisplayComponentBuilder().WithContent($"{label} content"));
    }

    [Test]
    public void Should_build_collapsible()
    {
        // Arrange
        var builder = new CollapsibleComponentBuilder()
            .WithId(3)
            .WithItem(CreateItem("First").WithExpanded(true))
            .WithItem(CreateItem("Second").WithDescription("The second item"));

        // Act
        var component = builder.Build();

        // Assert
        component.Id.ShouldBe(3);
        component.Type.ShouldBe(DiscordComponentType.Collapsible);
        component.MediaGalleryItems.ShouldBeNull();
        var items = component.CollapsibleItems.ShouldNotBeNull().ToList();
        items.Count.ShouldBe(2);
        items[0].Label.ShouldBe("First");
        items[0].Expanded.ShouldBe(true);
        items[1].Label.ShouldBe("Second");
        items[1].Description.ShouldBe("The second item");
    }

    [Test]
    public void Should_leave_id_unset()
    {
        // Act
        var component = new CollapsibleComponentBuilder().WithItem(CreateItem("First")).Build();

        // Assert
        component.Id.ShouldBeNull();
    }

    [Test]
    public void Should_accept_ten_items()
    {
        // Arrange
        var builder = new CollapsibleComponentBuilder();
        for (var i = 0; i < 10; i++)
        {
            builder.WithItem(CreateItem($"Item {i}"));
        }

        // Act
        var component = builder.Build();

        // Assert
        component.CollapsibleItems.ShouldNotBeNull().Count().ShouldBe(10);
    }

    [Test]
    public void Should_throw_for_more_than_ten_items()
    {
        // Arrange
        var builder = new CollapsibleComponentBuilder();
        for (var i = 0; i < 10; i++)
        {
            builder.WithItem(CreateItem($"Item {i}"));
        }

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithItem(CreateItem("Item 10")));
    }

    [Test]
    public void Should_throw_when_there_are_no_items()
    {
        // Arrange
        var builder = new CollapsibleComponentBuilder();

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_for_null_item()
    {
        // Act & Assert
        Should.Throw<ArgumentNullException>(() => new CollapsibleComponentBuilder().WithItem(null!));
    }

    [Test]
    public void Should_throw_when_an_item_is_invalid()
    {
        // Arrange
        var builder = new CollapsibleComponentBuilder().WithItem(new CollapsibleItemBuilder().WithLabel("Empty"));

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_for_nested_collapsible()
    {
        // Arrange
        var inner = new CollapsibleComponentBuilder().WithItem(CreateItem("Inner"));
        var builder = new CollapsibleComponentBuilder().WithItem(new CollapsibleItemBuilder().WithLabel("Outer").WithComponent(inner));

        // Act & Assert
        Should.Throw<InvalidEnumArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_map_items_to_data_model()
    {
        // Arrange
        var component = new CollapsibleComponentBuilder()
            .WithId(1)
            .WithItem(CreateItem("First").WithDescription("Desc").WithExpanded(true))
            .Build();

        // Act
        var data = component.ToDataModel();

        // Assert
        data.Type.ShouldBe(DiscordComponentType.Collapsible);
        data.Id.ShouldBe(1);
        var item = data.Items.ShouldNotBeNull().Single();
        item.Label.ShouldBe("First");
        item.Description.ShouldBe("Desc");
        item.Expanded.ShouldBe(true);
        item.Media.ShouldBeNull();
        item.Components.ShouldNotBeNull().Single().Type.ShouldBe(DiscordComponentType.TextDisplay);
    }
}
