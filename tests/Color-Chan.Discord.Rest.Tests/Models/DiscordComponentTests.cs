using System.Linq;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Rest.Tests.Models;

[TestFixture]
public class DiscordComponentTests
{
    private static readonly DiscordComponentData MediaGalleryData = new()
    {
        Type = DiscordComponentType.MediaGallery,
        Items =
        [
            new DiscordComponentItemData
            {
                Media = new DiscordUnfurledMediaItemData { Url = "https://example.com/a.png" },
                Description = "Alt",
                Spoiler = true
            }
        ]
    };

    private static readonly DiscordComponentData CollapsibleData = new()
    {
        Type = DiscordComponentType.Collapsible,
        Items =
        [
            new DiscordComponentItemData
            {
                Label = "Rules",
                Description = "Read before posting",
                Expanded = true,
                Components = [new DiscordComponentData { Type = DiscordComponentType.TextDisplay, Content = "Be nice" }]
            }
        ]
    };

    private static readonly DiscordComponentData OverflowMenuData = new()
    {
        Type = DiscordComponentType.OverflowMenu,
        Groups =
        [
            new DiscordOverflowMenuGroupData
            {
                Label = "Moderation",
                Components =
                [
                    new DiscordComponentData
                    {
                        Type = DiscordComponentType.MenuActionItem,
                        CustomId = "ban",
                        Label = "Ban",
                        MenuActionItemStyle = DiscordMenuActionItemStyle.Danger
                    }
                ]
            }
        ]
    };

    [Test]
    public void Should_expose_media_gallery_items_only_as_media_gallery_items()
    {
        // Act
        var component = new DiscordComponent(MediaGalleryData);

        // Assert
        component.CollapsibleItems.ShouldBeNull();
        var item = component.MediaGalleryItems.ShouldNotBeNull().Single();
        item.Media.Url.ShouldBe("https://example.com/a.png");
        item.Description.ShouldBe("Alt");
        item.Spoiler.ShouldBe(true);
    }

    [Test]
    public void Should_expose_collapsible_items_only_as_collapsible_items()
    {
        // Act
        var component = new DiscordComponent(CollapsibleData);

        // Assert
        component.MediaGalleryItems.ShouldBeNull();
        var item = component.CollapsibleItems.ShouldNotBeNull().Single();
        item.Label.ShouldBe("Rules");
        item.Description.ShouldBe("Read before posting");
        item.Expanded.ShouldBe(true);
        item.Components.Single().Content.ShouldBe("Be nice");
    }

    [Test]
    public void Should_expose_menu_action_item_style_only_for_menu_action_items()
    {
        // Act
        var component = new DiscordComponent(OverflowMenuData);

        // Assert
        var group = component.Groups.ShouldNotBeNull().Single();
        group.Label.ShouldBe("Moderation");
        var item = group.Components.Single();
        item.MenuActionItemStyle.ShouldBe(DiscordMenuActionItemStyle.Danger);
        item.ButtonStyle.ShouldBeNull();
    }

    [Test]
    public void Should_round_trip_media_gallery_items()
    {
        // Act
        var data = new DiscordComponent(MediaGalleryData).ToDataModel();

        // Assert
        var item = data.Items.ShouldNotBeNull().Single();
        item.Media.ShouldNotBeNull().Url.ShouldBe("https://example.com/a.png");
        item.Description.ShouldBe("Alt");
        item.Spoiler.ShouldBe(true);
        item.Label.ShouldBeNull();
        item.Components.ShouldBeNull();
    }

    [Test]
    public void Should_round_trip_collapsible_items()
    {
        // Act
        var data = new DiscordComponent(CollapsibleData).ToDataModel();

        // Assert
        var item = data.Items.ShouldNotBeNull().Single();
        var expected = CollapsibleData.Items!.Single();
        item.Label.ShouldBe(expected.Label);
        item.Description.ShouldBe(expected.Description);
        item.Expanded.ShouldBe(expected.Expanded);
        item.Media.ShouldBeNull();
        var child = item.Components.ShouldNotBeNull().Single();
        child.Type.ShouldBe(DiscordComponentType.TextDisplay);
        child.Content.ShouldBe("Be nice");
    }

    [Test]
    public void Should_round_trip_overflow_menu_groups()
    {
        // Act
        var data = new DiscordComponent(OverflowMenuData).ToDataModel();

        // Assert
        var group = data.Groups.ShouldNotBeNull().Single();
        group.Label.ShouldBe("Moderation");
        var item = group.Components.ShouldNotBeNull().Single();
        item.Type.ShouldBe(DiscordComponentType.MenuActionItem);
        item.CustomId.ShouldBe("ban");
        item.Style.ShouldBe((int)DiscordMenuActionItemStyle.Danger);
    }

    [Test]
    public void Should_not_throw_on_a_received_collapsible_item_without_label()
    {
        // Arrange
        var data = new DiscordComponentData
        {
            Type = DiscordComponentType.Collapsible,
            Items = [new DiscordComponentItemData { Components = [new DiscordComponentData { Type = DiscordComponentType.TextDisplay }] }]
        };

        // Act
        var component = new DiscordComponent(data);

        // Assert
        component.CollapsibleItems.ShouldNotBeNull().Single().Label.ShouldBeEmpty();
    }

    [Test]
    public void Should_not_throw_on_a_received_overflow_menu_group_without_components()
    {
        // Arrange
        var data = new DiscordComponentData
        {
            Type = DiscordComponentType.OverflowMenu,
            Groups = [new DiscordOverflowMenuGroupData { Label = "Empty", Components = null }]
        };

        // Act
        var component = new DiscordComponent(data);

        // Assert
        component.Groups.ShouldNotBeNull().Single().Components.ShouldBeEmpty();
    }

    [Test]
    public void Should_build_a_collapsible_from_models()
    {
        // Arrange
        IDiscordComponent component = new DiscordComponent
        {
            Type = DiscordComponentType.Collapsible,
            CollapsibleItems =
            [
                new DiscordCollapsibleItem
                {
                    Label = "Rules",
                    Components = [new DiscordComponent { Type = DiscordComponentType.TextDisplay, Content = "Be nice" }]
                }
            ]
        };

        // Act
        var data = component.ToDataModel();

        // Assert
        var item = data.Items.ShouldNotBeNull().Single();
        item.Label.ShouldBe("Rules");
        item.Components.ShouldNotBeNull().Single().Content.ShouldBe("Be nice");
    }
}