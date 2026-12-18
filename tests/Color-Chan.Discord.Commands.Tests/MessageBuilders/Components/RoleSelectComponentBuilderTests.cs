using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.Converters;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Select;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class RoleSelectComponentBuilderTests
{
    // Mirrors the relevant parts of Core's internal RegisterJsonOptions.
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new Uint64Converter() }
    };

    [Test]
    public void Should_build_role_select()
    {
        // Arrange
        var builder = new RoleSelectComponentBuilder()
            .WithId(7)
            .WithCustomId("roles")
            .WithPlaceholder("Pick a role")
            .WithMinValues(0)
            .WithMaxValues(2)
            .WithRequired(false)
            .AddDefaultRole(123);

        // Act
        var component = builder.Build();

        // Assert
        component.Id.ShouldBe(7);
        component.Type.ShouldBe(DiscordComponentType.RoleSelect);
        component.CustomId.ShouldBe("roles");
        component.Placeholder.ShouldBe("Pick a role");
        component.MinValues.ShouldBe(0);
        component.MaxValues.ShouldBe(2);
        component.Required.ShouldBe(false);
        var defaultValue = component.DefaultValues.ShouldNotBeNull().ShouldHaveSingleItem();
        defaultValue.Id.ShouldBe(123UL);
        defaultValue.Type.ShouldBe(DiscordSelectDefaultValueType.Role);
    }

    [Test]
    public void Should_serialize_role_select()
    {
        // Arrange
        var component = new RoleSelectComponentBuilder().WithCustomId("roles").AddDefaultRole(123).Build();

        // Act
        var json = JsonSerializer.Serialize(component.ToDataModel(), _jsonOptions);

        // Assert
        json.ShouldContain("\"type\":6");
        json.ShouldContain("\"custom_id\":\"roles\"");
        json.ShouldContain(
            """
            "default_values":[{"id":"123","type":"role"}]
            """
        );
        json.ShouldNotContain("min_values");
        json.ShouldNotContain("disabled");
    }

    [Test]
    public void Should_throw_for_more_than_25_default_roles()
    {
        // Arrange
        var builder = new RoleSelectComponentBuilder();
        for (ulong roleId = 1; roleId <= 25; roleId++)
        {
            builder.AddDefaultRole(roleId);
        }

        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => builder.AddDefaultRole(26));
    }

    [Test]
    public void Should_throw_for_duplicate_default_role()
    {
        // Arrange
        var builder = new RoleSelectComponentBuilder().AddDefaultRole(1);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.AddDefaultRole(1));
    }

    [Test]
    public void Should_throw_when_default_roles_exceed_max_values()
    {
        // Arrange
        var builder = new RoleSelectComponentBuilder().WithCustomId("roles").AddDefaultRole(1).AddDefaultRole(2);

        // Act & Assert
        Should.Throw<ArgumentException>(() => builder.Build());
    }

    [Test]
    public void Should_throw_when_custom_id_is_not_set()
    {
        // Act & Assert
        Should.Throw<ArgumentException>(() => new RoleSelectComponentBuilder().Build());
    }

    [Test]
    public void Should_be_accepted_by_action_row()
    {
        // Arrange
        var builder = new ActionRowComponentBuilder().WithSubComponent(new RoleSelectComponentBuilder().WithCustomId("roles"));

        // Act
        var component = builder.Build();

        // Assert
        component.ChildComponents.ShouldNotBeNull().ShouldHaveSingleItem().Type.ShouldBe(DiscordComponentType.RoleSelect);
    }
}