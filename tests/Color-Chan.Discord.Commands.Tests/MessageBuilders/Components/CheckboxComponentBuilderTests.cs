using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class CheckboxComponentBuilderTests
{
    [TestCase(true)]
    [TestCase(false)]
    public void Should_build_checkbox(bool isDefault)
    {
        // Arrange
        var builder = new CheckboxComponentBuilder()
            .WithId(6)
            .WithCustomId("agree")
            .WithDefault(isDefault);

        // Act
        var component = builder.Build();

        // Assert
        component.Id.ShouldBe(6);
        component.Type.ShouldBe(DiscordComponentType.Checkbox);
        component.CustomId.ShouldBe("agree");
        component.Default.ShouldNotBeNull().AsBoolean().ShouldBe(isDefault);
        component.Required.ShouldBeNull();
    }

    [Test]
    public void Should_leave_default_unset()
    {
        // Arrange
        var builder = new CheckboxComponentBuilder().WithCustomId("agree");

        // Act
        var component = builder.Build();

        // Assert
        component.Default.ShouldBeNull();
    }

    [Test]
    public void Should_accept_max_length_custom_id()
    {
        // Arrange
        var builder = new CheckboxComponentBuilder().WithCustomId(new string('a', 100));

        // Act
        var component = builder.Build();

        // Assert
        component.CustomId.ShouldNotBeNull().Length.ShouldBe(100);
    }

    [Test]
    public void Should_throw_for_empty_custom_id()
    {
        // Arrange
        var builder = new CheckboxComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithCustomId(string.Empty));
    }

    [Test]
    public void Should_throw_for_too_long_custom_id()
    {
        // Arrange
        var builder = new CheckboxComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.WithCustomId(new string('a', 101)));
    }

    [Test]
    public void Should_throw_when_custom_id_is_not_set()
    {
        // Arrange
        var builder = new CheckboxComponentBuilder();

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_serialize_checkbox_with_default()
    {
        // Arrange
        var jsonOptions = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
        var component = new CheckboxComponentBuilder().WithCustomId("agree").WithDefault(true).Build();

        // Act
        var json = JsonSerializer.Serialize(component.ToDataModel(), jsonOptions);

        // Assert
        json.ShouldContain("\"type\":23");
        json.ShouldContain("\"custom_id\":\"agree\"");
        json.ShouldContain("\"default\":true");
        json.ShouldNotContain("\"required\"");
    }

    [Test]
    public void Should_omit_unset_default_when_serializing()
    {
        // Arrange
        var jsonOptions = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
        var component = new CheckboxComponentBuilder().WithCustomId("agree").Build();

        // Act
        var json = JsonSerializer.Serialize(component.ToDataModel(), jsonOptions);

        // Assert
        json.ShouldContain("\"type\":23");
        json.ShouldNotContain("\"default\"");
    }
}
