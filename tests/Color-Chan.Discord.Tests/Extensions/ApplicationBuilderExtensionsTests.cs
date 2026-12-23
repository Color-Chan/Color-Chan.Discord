using System;
using Color_Chan.Discord.Extensions;
using Color_Chan.Discord.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Tests.Extensions;

[TestFixture]
public class ApplicationBuilderExtensionsTests
{
    private const string ValidPublicKey = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

    [Test]
    public void UseColorChanDiscord_should_throw_when_the_public_key_is_invalid()
    {
        // Arrange
        using var serviceProvider = BuildServiceProvider("PUBLIC_KEY", true);

        // Act & Assert
        Should.Throw<ArgumentException>(() => new ApplicationBuilder(serviceProvider).UseColorChanDiscord());
    }

    [TestCase(ValidPublicKey, true)]
    [TestCase("PUBLIC_KEY", false)]
    public void UseColorChanDiscord_should_accept_a_public_key_that_is_valid_or_not_used(string publicKey, bool verifyInteractions)
    {
        // Arrange
        using var serviceProvider = BuildServiceProvider(publicKey, verifyInteractions);

        // Act & Assert
        Should.NotThrow(() => new ApplicationBuilder(serviceProvider).UseColorChanDiscord());
    }

    [Test]
    public void UseColorChanDiscord_should_not_check_the_public_key_when_the_validator_does_not_use_it()
    {
        // Arrange
        using var serviceProvider = new ServiceCollection()
            .AddLogging()
            .AddSingleton(new Mock<IInteractionSignatureValidator>().Object)
            .AddColorChanDiscord("TOKEN", "PUBLIC_KEY", 1)
            .BuildServiceProvider();

        // Act & Assert
        Should.NotThrow(() => new ApplicationBuilder(serviceProvider).UseColorChanDiscord());
    }

    private static ServiceProvider BuildServiceProvider(string publicKey, bool verifyInteractions)
    {
        return new ServiceCollection()
            .AddLogging()
            .AddColorChanDiscord("TOKEN", publicKey, 1, configuration => configuration.VerifyInteractions = verifyInteractions)
            .BuildServiceProvider();
    }
}