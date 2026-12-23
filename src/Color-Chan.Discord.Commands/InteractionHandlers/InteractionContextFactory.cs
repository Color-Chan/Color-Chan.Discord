using System;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Configurations;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Guild;
using Color_Chan.Discord.Core.Common.Models.Interaction;

namespace Color_Chan.Discord.Commands.InteractionHandlers;

/// <inheritdoc />
public class InteractionContextFactory : IInteractionContextFactory
{
    private readonly IDiscordRestChannel _restChannel;
    private readonly IDiscordRestGuild _restGuild;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionContextFactory" />.
    /// </summary>
    /// <param name="restGuild">The REST class for guild API calls.</param>
    /// <param name="restChannel">The REST class for channel API calls.</param>
    public InteractionContextFactory(IDiscordRestGuild restGuild, IDiscordRestChannel restChannel)
    {
        _restGuild = restGuild;
        _restChannel = restChannel;
    }

    /// <inheritdoc />
    public async Task<IInteractionContext> CreateAsync(IDiscordInteraction interaction, InteractionHandlerConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(interaction.Data);

        // Load the guild and the channel at the same time, they are independent REST calls.
        var guildTask = GetGuildAsync(interaction, configuration);
        var channelTask = GetChannelAsync(interaction, configuration);
        await Task.WhenAll(guildTask, channelTask).ConfigureAwait(false);

        var guild = await guildTask.ConfigureAwait(false);
        var channel = await channelTask.ConfigureAwait(false);

        return new InteractionContext
        {
            User = interaction.User ?? interaction.GuildMember?.User ?? throw new NullReferenceException(nameof(IInteractionContext.User)),
            Message = interaction.Message,
            Member = interaction.GuildMember,
            GuildId = interaction.GuildId,
            ChannelId = interaction.ChannelId ?? interaction.User?.Id ?? throw new NullReferenceException(nameof(IInteractionContext.User)),
            ApplicationId = interaction.ApplicationId,
            Data = interaction.Data,
            InteractionId = interaction.Id,
            Token = interaction.Token,
            Channel = channel,
            Guild = guild,
            Permissions = interaction.Permissions,
            Entitlements = interaction.Entitlements,
            ContextType = interaction.ContextType,
            AuthorizingIntegrationOwners = interaction.AuthorizingIntegrationOwners,
            Locale = interaction.Locale,
            GuildLocale = interaction.GuildLocale
        };
    }

    private async Task<IDiscordChannel?> GetChannelAsync(IDiscordInteraction interaction, InteractionHandlerConfiguration configuration)
    {
        if (!configuration.EnableAutoGetChannel || interaction.ChannelId is null)
        {
            return null;
        }

        var channelResult = await _restChannel.GetChannelAsync(interaction.ChannelId.Value).ConfigureAwait(false);
        return channelResult.Entity;
    }

    private async Task<IDiscordGuild?> GetGuildAsync(IDiscordInteraction interaction, InteractionHandlerConfiguration configuration)
    {
        if (!configuration.EnableAutoGetGuild || interaction.GuildId is null)
        {
            return null;
        }

        var guildResult = await _restGuild.GetGuildAsync(interaction.GuildId.Value, true).ConfigureAwait(false);
        return guildResult.Entity;
    }
}