using System;
using System.Linq;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders;

[TestFixture]
public class ModalBuilderTests
{
    [Test]
    public void Should_build_modal_response()
    {
        // Arrange
        var builder = new ModalBuilder()
            .WithCustomId("feedback")
            .WithTitle("Feedback")
            .WithComponent(CreateLabel());

        // Act
        var data = builder.Build().ToDataModel();

        // Assert
        data.Type.ShouldBe(DiscordInteractionCallbackType.Modal);
        data.Data!.CustomId.ShouldBe("feedback");
        data.Data.Title.ShouldBe("Feedback");
        var label = data.Data.Components!.Single();
        label.Type.ShouldBe(DiscordComponentType.Label);
        label.Component!.TextInputStyle.ShouldBe(DiscordTextInputStyle.Paragraph);
    }

    [TestCase("")]
    [TestCase("This title is way too long for a discord modal title")]
    public void Should_throw_when_title_is_invalid(string title)
    {
        // Arrange
        var builder = new ModalBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithTitle(title));
    }

    [Test]
    public void Should_throw_when_custom_id_is_too_long()
    {
        // Arrange
        var builder = new ModalBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithCustomId(new string('a', 101)));
    }

    [Test]
    public void Should_throw_when_adding_more_than_five_components()
    {
        // Arrange
        var builder = new ModalBuilder();
        for (var i = 0; i < 5; i++)
        {
            builder.WithComponent(CreateLabel());
        }

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithComponent(CreateLabel()));
    }

    [Test]
    public void Should_throw_when_building_without_components()
    {
        // Arrange
        var builder = new ModalBuilder().WithCustomId("feedback").WithTitle("Feedback");

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_building_without_title()
    {
        // Arrange
        var builder = new ModalBuilder().WithCustomId("feedback").WithComponent(CreateLabel());

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    private static IDiscordComponent CreateLabel()
    {
        var textInput = new TextInputComponentBuilder()
            .WithCustomId("text")
            .WithStyle(DiscordTextInputStyle.Paragraph)
            .Build();

        return new LabelComponentBuilder()
            .WithLabel("Text")
            .WithComponent(textInput)
            .Build();
    }
}