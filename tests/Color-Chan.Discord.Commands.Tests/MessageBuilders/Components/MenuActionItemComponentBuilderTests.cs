using System;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Rest.Models;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class MenuActionItemComponentBuilderTests
{
    [Test]
    public void Should_build_menu_action_item()
    {
        // Arrange
        var emoji = new DiscordEmoji(new DiscordEmojiData { Id = 123, Name = "edit", IsAnimated = true });
        var builder = new MenuActionItemComponentBuilder()
            .WithId(7)
            .WithCustomId("edit")
            .WithLabel("Edit")
            .WithDescription("Edit the role")
            .WithStyle(DiscordMenuActionItemStyle.Default)
            .WithEmoji(emoji)
            .WithDisabled(true);

        // Act
        var component = builder.Build();

        // Assert
        component.Id.ShouldBe(7);
        component.Type.ShouldBe(DiscordComponentType.MenuActionItem);
        component.CustomId.ShouldBe("edit");
        component.Label.ShouldBe("Edit");
        component.Description.ShouldBe("Edit the role");
        component.MenuActionItemStyle.ShouldBe(DiscordMenuActionItemStyle.Default);
        component.Emoji.ShouldBeSameAs(emoji);
        component.Disabled.ShouldBe(true);
        component.Url.ShouldBeNull();
        component.ButtonStyle.ShouldBeNull();
    }

    [Test]
    public void Should_leave_optional_fields_unset()
    {
        // Act
        var component = new MenuActionItemComponentBuilder().WithCustomId("edit").WithLabel("Edit").Build();

        // Assert
        component.Id.ShouldBeNull();
        component.MenuActionItemStyle.ShouldBeNull();
        component.Description.ShouldBeNull();
        component.Emoji.ShouldBeNull();
        component.Disabled.ShouldBeNull();
        component.Url.ShouldBeNull();
    }

    [TestCase(DiscordMenuActionItemStyle.Default)]
    [TestCase(DiscordMenuActionItemStyle.Danger)]
    public void Should_build_non_link_style(DiscordMenuActionItemStyle style)
    {
        // Act
        var component = new MenuActionItemComponentBuilder().WithCustomId("action").WithLabel("Action").WithStyle(style).Build();

        // Assert
        component.MenuActionItemStyle.ShouldBe(style);
        component.CustomId.ShouldBe("action");
    }

    [Test]
    public void Should_build_link_item()
    {
        // Act
        var component = new MenuActionItemComponentBuilder()
            .WithLabel("Docs")
            .WithStyle(DiscordMenuActionItemStyle.Link)
            .WithUrl("https://discord.com")
            .Build();

        // Assert
        component.MenuActionItemStyle.ShouldBe(DiscordMenuActionItemStyle.Link);
        component.Url.ShouldBe("https://discord.com");
        component.CustomId.ShouldBeNull();
    }

    [TestCase(DiscordMenuActionItemStyle.Default, 1)]
    [TestCase(DiscordMenuActionItemStyle.Danger, 2)]
    public void Should_map_to_data_model(DiscordMenuActionItemStyle style, int expectedStyle)
    {
        // Arrange
        var component = new MenuActionItemComponentBuilder()
            .WithCustomId("action")
            .WithLabel("Action")
            .WithDescription("Does something")
            .WithStyle(style)
            .WithEmoji(new DiscordEmoji(new DiscordEmojiData { Name = "🔴" }))
            .Build();

        // Act
        var data = component.ToDataModel();

        // Assert
        data.Type.ShouldBe(DiscordComponentType.MenuActionItem);
        data.Style.ShouldBe(expectedStyle);
        data.CustomId.ShouldBe("action");
        data.Label.ShouldBe("Action");
        data.Description.ShouldBe("Does something");
        data.Emoji.ShouldNotBeNull().Name.ShouldBe("🔴");
    }

    [Test]
    public void Should_map_link_item_to_data_model()
    {
        // Arrange
        var component = new MenuActionItemComponentBuilder()
            .WithLabel("Docs")
            .WithStyle(DiscordMenuActionItemStyle.Link)
            .WithUrl("https://discord.com")
            .Build();

        // Act
        var data = component.ToDataModel();

        // Assert
        data.Style.ShouldBe(3);
        data.Url.ShouldBe("https://discord.com");
        data.CustomId.ShouldBeNull();
    }

    [Test]
    public void Should_omit_style_from_data_model_when_unset()
    {
        // Arrange
        var component = new MenuActionItemComponentBuilder().WithCustomId("action").WithLabel("Action").Build();

        // Act
        var data = component.ToDataModel();

        // Assert
        data.Style.ShouldBeNull();
    }

    [TestCase(1)]
    [TestCase(MenuActionItemComponentBuilder.MaxCustomIdLength)]
    public void Should_accept_custom_id_within_limits(int length)
    {
        // Act
        var component = new MenuActionItemComponentBuilder().WithCustomId(new string('a', length)).WithLabel("Action").Build();

        // Assert
        component.CustomId.ShouldNotBeNull().Length.ShouldBe(length);
    }

    [TestCase("")]
    [TestCase(null)]
    public void Should_throw_for_empty_custom_id(string? customId)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new MenuActionItemComponentBuilder().WithCustomId(customId!));
    }

    [Test]
    public void Should_throw_for_too_long_custom_id()
    {
        // Arrange
        var customId = new string('a', MenuActionItemComponentBuilder.MaxCustomIdLength + 1);

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new MenuActionItemComponentBuilder().WithCustomId(customId));
    }

    [TestCase(1)]
    [TestCase(MenuActionItemComponentBuilder.MaxLabelLength)]
    public void Should_accept_label_within_limits(int length)
    {
        // Act
        var component = new MenuActionItemComponentBuilder().WithCustomId("action").WithLabel(new string('a', length)).Build();

        // Assert
        component.Label.ShouldNotBeNull().Length.ShouldBe(length);
    }

    [TestCase("")]
    [TestCase(null)]
    public void Should_throw_for_empty_label(string? label)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new MenuActionItemComponentBuilder().WithLabel(label!));
    }

    [Test]
    public void Should_throw_for_too_long_label()
    {
        // Arrange
        var label = new string('a', MenuActionItemComponentBuilder.MaxLabelLength + 1);

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new MenuActionItemComponentBuilder().WithLabel(label));
    }

    [TestCase(1)]
    [TestCase(MenuActionItemComponentBuilder.MaxDescriptionLength)]
    public void Should_accept_description_within_limits(int length)
    {
        // Act
        var component = new MenuActionItemComponentBuilder()
            .WithCustomId("action")
            .WithLabel("Action")
            .WithDescription(new string('a', length))
            .Build();

        // Assert
        component.Description.ShouldNotBeNull().Length.ShouldBe(length);
    }

    [TestCase("")]
    [TestCase(null)]
    public void Should_throw_for_empty_description(string? description)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new MenuActionItemComponentBuilder().WithDescription(description!));
    }

    [Test]
    public void Should_throw_for_too_long_description()
    {
        // Arrange
        var description = new string('a', MenuActionItemComponentBuilder.MaxDescriptionLength + 1);

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new MenuActionItemComponentBuilder().WithDescription(description));
    }

    [TestCase(1)]
    [TestCase(MenuActionItemComponentBuilder.MaxUrlLength)]
    public void Should_accept_url_within_limits(int length)
    {
        // Act
        var component = new MenuActionItemComponentBuilder()
            .WithLabel("Docs")
            .WithStyle(DiscordMenuActionItemStyle.Link)
            .WithUrl(new string('a', length))
            .Build();

        // Assert
        component.Url.ShouldNotBeNull().Length.ShouldBe(length);
    }

    [TestCase("")]
    [TestCase(null)]
    public void Should_throw_for_empty_url(string? url)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new MenuActionItemComponentBuilder().WithUrl(url!));
    }

    [Test]
    public void Should_throw_for_too_long_url()
    {
        // Arrange
        var url = new string('a', MenuActionItemComponentBuilder.MaxUrlLength + 1);

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new MenuActionItemComponentBuilder().WithUrl(url));
    }

    [TestCase(0)]
    [TestCase(4)]
    public void Should_throw_for_undefined_style(int style)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new MenuActionItemComponentBuilder().WithStyle((DiscordMenuActionItemStyle)style));
    }

    [Test]
    public void Should_throw_when_label_is_not_set()
    {
        // Arrange
        var builder = new MenuActionItemComponentBuilder().WithCustomId("action");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build()).Message.ShouldContain("Label");
    }

    [TestCase(null)]
    [TestCase(DiscordMenuActionItemStyle.Default)]
    [TestCase(DiscordMenuActionItemStyle.Danger)]
    public void Should_throw_when_non_link_item_has_no_custom_id(DiscordMenuActionItemStyle? style)
    {
        // Arrange
        var builder = new MenuActionItemComponentBuilder().WithLabel("Action");
        if (style is not null)
        {
            builder.WithStyle(style.Value);
        }

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build()).Message.ShouldContain("Custom ID");
    }

    [TestCase(null)]
    [TestCase(DiscordMenuActionItemStyle.Default)]
    [TestCase(DiscordMenuActionItemStyle.Danger)]
    public void Should_throw_when_non_link_item_has_url(DiscordMenuActionItemStyle? style)
    {
        // Arrange
        var builder = new MenuActionItemComponentBuilder().WithCustomId("action").WithLabel("Action").WithUrl("https://discord.com");
        if (style is not null)
        {
            builder.WithStyle(style.Value);
        }

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build()).Message.ShouldContain("URL");
    }

    [Test]
    public void Should_throw_when_link_item_has_no_url()
    {
        // Arrange
        var builder = new MenuActionItemComponentBuilder().WithLabel("Docs").WithStyle(DiscordMenuActionItemStyle.Link);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build()).Message.ShouldContain("URL");
    }

    [Test]
    public void Should_throw_when_link_item_has_custom_id()
    {
        // Arrange
        var builder = new MenuActionItemComponentBuilder()
            .WithLabel("Docs")
            .WithStyle(DiscordMenuActionItemStyle.Link)
            .WithUrl("https://discord.com")
            .WithCustomId("docs");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build()).Message.ShouldContain("custom ID");
    }

    [Test]
    public void Should_return_same_builder_from_with_methods()
    {
        // Arrange
        var builder = new MenuActionItemComponentBuilder();

        // Act & Assert
        builder.WithId(1).ShouldBeSameAs(builder);
        builder.WithCustomId("action").ShouldBeSameAs(builder);
        builder.WithLabel("Action").ShouldBeSameAs(builder);
        builder.WithDescription("Description").ShouldBeSameAs(builder);
        builder.WithStyle(DiscordMenuActionItemStyle.Danger).ShouldBeSameAs(builder);
        builder.WithUrl("https://discord.com").ShouldBeSameAs(builder);
        builder.WithEmoji(new DiscordEmoji(new DiscordEmojiData { Name = "🔴" })).ShouldBeSameAs(builder);
        builder.WithDisabled(false).ShouldBeSameAs(builder);
    }
}
