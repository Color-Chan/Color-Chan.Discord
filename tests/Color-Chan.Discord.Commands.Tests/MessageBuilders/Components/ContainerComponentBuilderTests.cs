using System.ComponentModel;
using System.Linq;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Core.Common.API.DataModels;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.MessageBuilders.Components;

[TestFixture]
public class ContainerComponentBuilderTests
{
    [Test]
    public void Should_allow_collapsible_child()
    {
        // Arrange
        var collapsible = new CollapsibleComponentBuilder().WithItem(
            new CollapsibleItemBuilder().WithLabel("FAQ").WithComponent(new TextDisplayComponentBuilder().WithContent("Hello"))
        );
        var builder = new ContainerComponentBuilder().WithSubComponent(collapsible);

        // Act
        var component = builder.Build();

        // Assert
        component.Type.ShouldBe(DiscordComponentType.Container);
        component.ChildComponents.ShouldNotBeNull().Single().Type.ShouldBe(DiscordComponentType.Collapsible);
    }

    [Test]
    public void Should_throw_for_container_child()
    {
        // Arrange
        var builder = new ContainerComponentBuilder().WithSubComponent(
            new ContainerComponentBuilder().WithSubComponent(new TextDisplayComponentBuilder().WithContent("Hello"))
        );

        // Act & Assert
        Should.Throw<InvalidEnumArgumentException>(() => builder.Build());
    }
}
