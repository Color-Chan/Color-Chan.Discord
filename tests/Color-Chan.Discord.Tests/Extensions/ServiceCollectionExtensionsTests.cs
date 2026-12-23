using Color_Chan.Discord.Extensions;
using Color_Chan.Discord.Rest.Services;
using Color_Chan.Discord.Rest.Services.Implementations;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Tests.Extensions;

[TestFixture]
public class ServiceCollectionExtensionsTests
{
    [Test]
    public void AddColorChanDiscord_should_register_the_permission_calculator()
    {
        // Arrange
        using var serviceProvider = new ServiceCollection()
            .AddLogging()
            .AddColorChanDiscord("TOKEN", "PUBLIC_TOKEN", 1)
            .BuildServiceProvider();

        // Act
        var calculator = serviceProvider.GetService<IDiscordPermissionCalculator>();

        // Assert
        calculator.ShouldBeOfType<DiscordPermissionCalculator>();
    }
}
