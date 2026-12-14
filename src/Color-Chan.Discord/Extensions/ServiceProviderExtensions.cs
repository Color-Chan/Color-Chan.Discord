using System;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Color_Chan.Discord.Extensions;

/// <summary>
///     Contains all the extension methods for <see cref="IServiceProvider" />.
/// </summary>
public static class ServiceProviderExtensions
{
    /// <summary>
    ///     Registers all slash commands from the <see cref="Assembly" />s to the <see cref="ISlashCommandService" />.
    /// </summary>
    /// <param name="serviceProvider">The <see cref="IServiceProvider" /> that contains the services where the <see cref="ISlashCommandService" /> is registered.</param>
    /// <param name="assemblies">The <see cref="Assembly" />s where the commands are located.</param>
    /// <returns>
    ///     The updated <see cref="IServiceProvider" />.
    /// </returns>
    public static async Task<IServiceProvider> RegisterSlashCommandsAsync(this IServiceProvider serviceProvider, params Assembly[] assemblies)
    {
        var scope = serviceProvider.CreateAsyncScope();

        // Get the slash command service.
        var commandService = scope.ServiceProvider.GetRequiredService<ISlashCommandService>();

        // Add all commands in an assembly to the slash command service.
        await commandService.AddInteractionCommandsAsync(assemblies).ConfigureAwait(false);

        // Get the slash command service.
        var componentService = scope.ServiceProvider.GetRequiredService<IComponentService>();

        // Add all components in an assembly to the component service.
        await componentService.AddComponentsAsync(assemblies).ConfigureAwait(false);

        // Add all modal handlers in an assembly to the modal service.
        var modalService = scope.ServiceProvider.GetRequiredService<IModalService>();
        await modalService.AddModalsAsync(assemblies).ConfigureAwait(false);

        return serviceProvider;
    }
}