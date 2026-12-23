using System.Collections.Generic;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Core.Common.Models.Entitlement;
using Color_Chan.Discord.Core.Common.Models.Guild;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Common.Models.Message;

namespace Color_Chan.Discord.Commands.Models.Contexts;

/// <inheritdoc />
public class InteractionContext : IInteractionContext
{
    /// <summary>
    ///     Initializes a new, empty instance of the <see cref="InteractionContext" /> class.
    /// </summary>
    public InteractionContext()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="InteractionContext" /> class by copying an existing context.
    /// </summary>
    /// <param name="context">The context to copy.</param>
    protected InteractionContext(IInteractionContext context)
    {
        Member = context.Member;
        User = context.User;
        Message = context.Message;
        Data = context.Data;
        GuildId = context.GuildId;
        ChannelId = context.ChannelId;
        ApplicationId = context.ApplicationId;
        Token = context.Token;
        InteractionId = context.InteractionId;
        MethodName = context.MethodName;
        Guild = context.Guild;
        Channel = context.Channel;
        Permissions = context.Permissions;
        Entitlements = context.Entitlements;
        ContextType = context.ContextType;
        AuthorizingIntegrationOwners = context.AuthorizingIntegrationOwners;
        Locale = context.Locale;
        GuildLocale = context.GuildLocale;
    }

    /// <inheritdoc />
    public IDiscordGuildMember? Member { get; init; }

    /// <inheritdoc />
    public IDiscordUser User { get; init; } = null!;

    /// <inheritdoc />
    public IDiscordMessage? Message { get; init; }

    /// <inheritdoc />
    public IDiscordInteractionRequest Data { get; init; } = null!;

    /// <inheritdoc />
    public ulong? GuildId { get; set; }

    /// <inheritdoc />
    public ulong ChannelId { get; set; }

    /// <inheritdoc />
    public ulong ApplicationId { get; init; }

    /// <inheritdoc />
    public string Token { get; init; } = null!;

    /// <inheritdoc />
    public ulong InteractionId { get; init; }

    /// <inheritdoc />
    public string? MethodName { get; set; }

    /// <inheritdoc />
    public IDiscordGuild? Guild { get; init; }

    /// <inheritdoc />
    public IDiscordChannel? Channel { get; init; }

    /// <inheritdoc />
    public DiscordPermission? Permissions { get; init; }

    /// <inheritdoc />
    public IEnumerable<IDiscordEntitlement> Entitlements { get; init; } = new List<IDiscordEntitlement>();

    /// <inheritdoc />
    public DiscordInteractionContextType? ContextType { get; init; }

    /// <inheritdoc />
    public IDiscordAuthorizingIntegrationOwners? AuthorizingIntegrationOwners { get; init; }

    /// <inheritdoc />
    public string? Locale { get; init; }

    /// <inheritdoc />
    public string? GuildLocale { get; init; }
}