using System;
using System.ComponentModel;
using System.Linq;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class CollapsibleItemBuilderTests
{
    private static IComponentBuilder ComponentOfType(DiscordComponentType type)
    {
        var builder = new Mock<IComponentBuilder>();
        builder.Setup(componentBuilder => componentBuilder.Build()).Returns(new DiscordComponent { Type = type });
        return builder.Object;
    }

    [Test]
    public void Should_build_collapsible_item()
    {
        // Arrange
        var builder = new CollapsibleItemBuilder()
            .WithLabel("FAQ")
            .WithDescription("Frequently asked questions")
            .WithExpanded(true)
            .WithComponent(new TextDisplayComponentBuilder().WithContent("Hello"))
            .WithComponent(new SeparatorComponentBuilder());

        // Act
        var item = builder.Build();

        // Assert
        item.Label.ShouldBe("FAQ");
        item.Description.ShouldBe("Frequently asked questions");
        item.Expanded.ShouldBe(true);
        var components = item.Components.ToList();
        components.Count.ShouldBe(2);
        components[0].Type.ShouldBe(DiscordComponentType.TextDisplay);
        components[1].Type.ShouldBe(DiscordComponentType.Separator);
    }

    [Test]
    public void Should_leave_optional_fields_unset()
    {
        // Act
        var item = new CollapsibleItemBuilder()
            .WithLabel("FAQ")
            .WithComponent(new TextDisplayComponentBuilder().WithContent("Hello"))
            .Build();

        // Assert
        item.Description.ShouldBeNull();
        item.Expanded.ShouldBeNull();
    }

    [TestCase(1)]
    [TestCase(100)]
    public void Should_accept_label_length_within_limits(int length)
    {
        // Arrange
        var label = new string('a', length);

        // Act
        var item = new CollapsibleItemBuilder()
            .WithLabel(label)
            .WithComponent(new TextDisplayComponentBuilder().WithContent("Hello"))
            .Build();

        // Assert
        item.Label.ShouldBe(label);
    }

    [TestCase("")]
    [TestCase(null)]
    public void Should_throw_for_empty_label(string? label)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new CollapsibleItemBuilder().WithLabel(label!));
    }

    [Test]
    public void Should_throw_for_too_long_label()
    {
        // Arrange
        var label = new string('a', 101);

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new CollapsibleItemBuilder().WithLabel(label));
    }

    [TestCase(1)]
    [TestCase(100)]
    public void Should_accept_description_length_within_limits(int length)
    {
        // Arrange
        var description = new string('a', length);

        // Act
        var item = new CollapsibleItemBuilder()
            .WithLabel("FAQ")
            .WithDescription(description)
            .WithComponent(new TextDisplayComponentBuilder().WithContent("Hello"))
            .Build();

        // Assert
        item.Description.ShouldBe(description);
    }

    [Test]
    public void Should_throw_for_empty_description()
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new CollapsibleItemBuilder().WithDescription(string.Empty));
    }

    [Test]
    public void Should_throw_for_too_long_description()
    {
        // Arrange
        var description = new string('a', 101);

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new CollapsibleItemBuilder().WithDescription(description));
    }

    [Test]
    public void Should_throw_for_null_description()
    {
        // Act & Assert
        Should.Throw<ArgumentNullException>(() => new CollapsibleItemBuilder().WithDescription(null!));
    }

    [Test]
    public void Should_throw_for_null_component()
    {
        // Act & Assert
        Should.Throw<ArgumentNullException>(() => new CollapsibleItemBuilder().WithComponent(null!));
    }

    [Test]
    public void Should_throw_when_label_is_not_set()
    {
        // Arrange
        var builder = new CollapsibleItemBuilder().WithComponent(new TextDisplayComponentBuilder().WithContent("Hello"));

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_there_are_no_components()
    {
        // Arrange
        var builder = new CollapsibleItemBuilder().WithLabel("FAQ");

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => builder.Build());
    }

    [TestCase(DiscordComponentType.ActionRow)]
    [TestCase(DiscordComponentType.Section)]
    [TestCase(DiscordComponentType.TextDisplay)]
    [TestCase(DiscordComponentType.MediaGallery)]
    [TestCase(DiscordComponentType.File)]
    [TestCase(DiscordComponentType.Separator)]
    public void Should_accept_allowed_component_types(DiscordComponentType type)
    {
        // Arrange
        var builder = new CollapsibleItemBuilder().WithLabel("FAQ").WithComponent(ComponentOfType(type));

        // Act
        var item = builder.Build();

        // Assert
        item.Components.Single().Type.ShouldBe(type);
    }

    [TestCase(DiscordComponentType.Button)]
    [TestCase(DiscordComponentType.StringSelect)]
    [TestCase(DiscordComponentType.Thumbnail)]
    [TestCase(DiscordComponentType.Container)]
    [TestCase(DiscordComponentType.Collapsible)]
    [TestCase(DiscordComponentType.Label)]
    public void Should_throw_for_disallowed_component_types(DiscordComponentType type)
    {
        // Arrange
        var builder = new CollapsibleItemBuilder().WithLabel("FAQ").WithComponent(ComponentOfType(type));

        // Act & Assert
        Should.Throw<InvalidEnumArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_for_nested_collapsible()
    {
        // Arrange
        var nested = new CollapsibleComponentBuilder().WithItem(
            new CollapsibleItemBuilder().WithLabel("Inner").WithComponent(new TextDisplayComponentBuilder().WithContent("Hello"))
        );
        var builder = new CollapsibleItemBuilder().WithLabel("Outer").WithComponent(nested);

        // Act & Assert
        Should.Throw<InvalidEnumArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_map_to_data_model()
    {
        // Arrange
        IDiscordCollapsibleItem item = new CollapsibleItemBuilder()
            .WithLabel("FAQ")
            .WithDescription("Questions")
            .WithExpanded(false)
            .WithComponent(new TextDisplayComponentBuilder().WithContent("Hello"))
            .Build();

        // Act
        var data = item.ToDataModel();

        // Assert
        data.Label.ShouldBe("FAQ");
        data.Description.ShouldBe("Questions");
        data.Expanded.ShouldBe(false);
        data.Components.ShouldNotBeNull().Single().Type.ShouldBe(DiscordComponentType.TextDisplay);
    }
}
