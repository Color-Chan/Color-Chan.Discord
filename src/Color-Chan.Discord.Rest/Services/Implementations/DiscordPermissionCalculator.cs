using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Services;
using Color_Chan.Discord.Core;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.Rest;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Guild;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Rest.Services.Implementations;

/// <inheritdoc />
public class DiscordPermissionCalculator : IDiscordPermissionCalculator
{
    private static readonly DiscordPermission AllPermissions = CombinePermissions(Enum.GetValues<DiscordPermission>());

    private readonly ICacheService _cacheService;
    private readonly DiscordTokens _discordTokens;
    private readonly IDiscordRestChannel _restChannel;
    private readonly IDiscordRestGuild _restGuild;
    private readonly IDiscordRestUser _restUser;

    /// <summary>
    ///     Initializes a new <see cref="DiscordPermissionCalculator" />.
    /// </summary>
    /// <param name="restGuild">The <see cref="IDiscordRestGuild" /> REST client.</param>
    /// <param name="restChannel">The <see cref="IDiscordRestChannel" /> REST client.</param>
    /// <param name="restUser">The <see cref="IDiscordRestUser" /> REST client, used to get the user ID of the bot.</param>
    /// <param name="cacheService">The <see cref="ICacheService" /> that stores the user ID of the bot.</param>
    /// <param name="discordTokens">
    ///     The <see cref="DiscordTokens" /> with the application ID, which keeps the cached user IDs of different bots apart.
    /// </param>
    public DiscordPermissionCalculator(
        IDiscordRestGuild restGuild,
        IDiscordRestChannel restChannel,
        IDiscordRestUser restUser,
        ICacheService cacheService,
        DiscordTokens discordTokens
    )
    {
        _restGuild = restGuild;
        _restChannel = restChannel;
        _restUser = restUser;
        _cacheService = cacheService;
        _discordTokens = discordTokens;
    }

    /// <inheritdoc />
    public async Task<Result<DiscordPermission?>> CalculatePermissionAsync(ulong guildId, ulong channelId)
    {
        // Get the guild.
        var guildResult = await _restGuild.GetGuildAsync(guildId).ConfigureAwait(false);
        if (!guildResult.IsSuccessful)
        {
            return Result<DiscordPermission?>.FromError(null, guildResult.ErrorResult ?? new ErrorResult("Failed to get the guild"));
        }

        var guild = guildResult.Entity ?? throw new NullReferenceException("Failed to get the guild");

        // Get the bot user.
        var botUserIdResult = await GetBotUserIdAsync().ConfigureAwait(false);
        if (!botUserIdResult.IsSuccessful)
        {
            return Result<DiscordPermission?>.FromError(null, botUserIdResult.ErrorResult);
        }

        var botUserId = botUserIdResult.Entity;
        var botMemberResult = await _restGuild.GetGuildMemberAsync(guildId, botUserId).ConfigureAwait(false);
        if (!botMemberResult.IsSuccessful)
        {
            return Result<DiscordPermission?>.FromError(null, botMemberResult.ErrorResult ?? new ErrorResult("Guild member does not exist"));
        }

        var botMember = botMemberResult.Entity ?? throw new NullReferenceException("Failed to get the bot member");

        var basePermissions = GetBasePermissions(guild, guildId, botMember);
        if (guild.OwnerId == botUserId || basePermissions.HasFlag(DiscordPermission.Administrator))
        {
            // Owners and administrators bypass all the channel overwrites.
            return Result<DiscordPermission?>.FromSuccess(AllPermissions);
        }

        // Get the channel.
        var channelResult = await _restChannel.GetChannelAsync(channelId).ConfigureAwait(false);
        if (!channelResult.IsSuccessful)
        {
            if (channelResult.ErrorResult?.ErrorMessage is "Missing Access" or "Unknown Channel")
            {
                // Assume it doesn't have access to see the channel.
                return Result<DiscordPermission?>.FromSuccess(basePermissions & ~(DiscordPermission.ViewChannel | DiscordPermission.SendMessages));
            }

            return Result<DiscordPermission?>.FromError(null, channelResult.ErrorResult ?? new ErrorResult("Failed to get the channel"));
        }

        var channel = channelResult.Entity ?? throw new NullReferenceException("Failed to get the channel");
        var overwrites = channel.PermissionOverwrites?.ToList() ?? throw new NullReferenceException("Missing permission overwrites");

        // The order matters: every level overrules the previous one.
        var permissions = ApplyOverwrites(basePermissions, overwrites.Where(x => x.TargetId == guildId));
        permissions = ApplyOverwrites(permissions, overwrites.Where(x => botMember.Roles.Contains(x.TargetId)));
        permissions = ApplyOverwrites(permissions, overwrites.Where(x => x.TargetId == botUserId));

        return Result<DiscordPermission?>.FromSuccess(permissions);
    }

    private async Task<Result<ulong>> GetBotUserIdAsync()
    {
        // The application id can't be used, it differs from the user id for older bots.
        var cacheKey = $"bot-user-id:{_discordTokens.ApplicationId.ToString()}";
        var cachedUserId = await _cacheService.GetValueAsync<ulong>(cacheKey).ConfigureAwait(false);
        if (cachedUserId.IsSuccessful)
        {
            return cachedUserId;
        }

        var userResult = await _restUser.GetCurrentUser().ConfigureAwait(false);
        if (!userResult.IsSuccessful)
        {
            return Result<ulong>.FromError(default, userResult.ErrorResult);
        }

        var user = userResult.Entity ?? throw new NullReferenceException("Failed to get the bot user");

        // The user id of a bot never changes, so it doesn't have to expire.
        await _cacheService.CacheValueAsync(cacheKey, user.Id, null, absoluteExpirationRelativeToNow: null).ConfigureAwait(false);
        return Result<ulong>.FromSuccess(user.Id);
    }

    private static DiscordPermission GetBasePermissions(IDiscordGuild guild, ulong guildId, IDiscordGuildMember member)
    {
        // The id of the @everyone role is the guild id. Discord doesn't include it in the roles of a member.
        var roles = guild.Roles.Where(role => role.Id == guildId || member.Roles.Contains(role.Id));
        return CombinePermissions(roles.Select(role => role.Permissions));
    }

    private static DiscordPermission ApplyOverwrites(DiscordPermission permissions, IEnumerable<IDiscordOverwrite> overwrites)
    {
        // An allow wins from a deny on the same level, so all the denies have to be applied first.
        var levelOverwrites = overwrites.ToList();
        permissions &= ~CombinePermissions(levelOverwrites.Select(x => x.Deny));
        permissions |= CombinePermissions(levelOverwrites.Select(x => x.Allow));
        return permissions;
    }

    private static DiscordPermission CombinePermissions(IEnumerable<DiscordPermission> permissions)
    {
        return permissions.Aggregate(DiscordPermission.None, (current, permission) => current | permission);
    }
}
