using System;
using System.ComponentModel;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Rest.Models;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class SectionComponentBuilderTests
{
    private static SectionComponentBuilder CreateSection()
    {
        return new SectionComponentBuilder().WithSubComponent(new TextDisplayComponentBuilder().WithContent("Hello"));
    }

    private static IComponentBuilder CreateComponent(DiscordComponentType type)
    {
        var componentBuilder = new Mock<IComponentBuilder>();
        componentBuilder.Setup(builder => builder.Build()).Returns(new DiscordComponent { Type = type, CustomId = "item", Label = "item" });
        return componentBuilder.Object;
    }

    [Test]
    public void Should_build_section_without_accessory()
    {
        // Arrange
        var builder = CreateSection();

        // Act
        var component = builder.Build();

        // Assert
        component.Type.ShouldBe(DiscordComponentType.Section);
        component.Accessory.ShouldBeNull();
    }

    [Test]
    public void Should_accept_overflow_menu_accessory()
    {
        // Arrange
        var overflowMenu = new OverflowMenuComponentBuilder()
            .WithGroup(new OverflowMenuGroupBuilder().WithItem(CreateComponent(DiscordComponentType.MenuActionItem)));
        var builder = CreateSection().WithAccessory(overflowMenu);

        // Act
        var component = builder.Build();

        // Assert
        component.Accessory.ShouldNotBeNull().Type.ShouldBe(DiscordComponentType.OverflowMenu);
    }

    [Test]
    public void Should_accept_button_accessory()
    {
        // Arrange
        var button = new ButtonComponentBuilder().WithCustomId("button").WithLabel("Button").WithStyle(DiscordButtonStyle.Primary);
        var builder = CreateSection().WithAccessory(button);

        // Act
        var component = builder.Build();

        // Assert
        component.Accessory.ShouldNotBeNull().Type.ShouldBe(DiscordComponentType.Button);
    }

    [Test]
    public void Should_accept_thumbnail_accessory()
    {
        // Arrange
        var thumbnail = new ThumbnailComponentBuilder().WithUrl("https://example.com/image.png");
        var builder = CreateSection().WithAccessory(thumbnail);

        // Act
        var component = builder.Build();

        // Assert
        component.Accessory.ShouldNotBeNull().Type.ShouldBe(DiscordComponentType.Thumbnail);
    }

    [TestCase(DiscordComponentType.TextDisplay)]
    [TestCase(DiscordComponentType.StringSelect)]
    [TestCase(DiscordComponentType.MenuActionItem)]
    public void Should_throw_when_accessory_type_is_invalid(DiscordComponentType type)
    {
        // Arrange
        var builder = CreateSection().WithAccessory(CreateComponent(type));

        // Act & Assert
        Should.Throw<InvalidEnumArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_section_has_no_sub_components()
    {
        // Arrange
        var builder = new SectionComponentBuilder();

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => builder.Build());
    }
}
