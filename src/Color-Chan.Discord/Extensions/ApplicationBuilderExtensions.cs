using System;
using Color_Chan.Discord.Configurations;
using Color_Chan.Discord.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Color_Chan.Discord.Extensions;

/// <summary>
///     Contains all the extension methods for <see cref="IApplicationBuilder" />.
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    ///     Adds configurations needed for Color-Chan.Discord.
    /// </summary>
    /// <param name="app">The <see cref="IApplicationBuilder" />.</param>
    /// <returns>
    ///     The updated <see cref="IApplicationBuilder" />.
    /// </returns>
    /// <exception cref="ArgumentException">Thrown when interactions are verified and the public key is not valid.</exception>
    public static IApplicationBuilder UseColorChanDiscord(this IApplicationBuilder app)
    {
        ValidatePublicKey(app.ApplicationServices);

        // Enables the ability to read the raw body data in a api controller.
        // This is needed for the authentication.
        app.Use((context, next) =>
            {
                context.Request.EnableBuffering();
                return next();
            }
        );

        return app;
    }

    private static void ValidatePublicKey(IServiceProvider serviceProvider)
    {
        var configuration = serviceProvider.GetRequiredService<IOptions<InteractionsConfiguration>>().Value;
        if (!configuration.VerifyInteractions)
        {
            return;
        }

        // Creating the default validator checks the key, so a wrong key fails at startup instead of on every request.
        // A custom validator might not use the key, so the key is not checked separately.
        using var scope = serviceProvider.CreateScope();
        scope.ServiceProvider.GetRequiredService<IInteractionSignatureValidator>();
    }
}