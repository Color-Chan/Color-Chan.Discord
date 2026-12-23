using System.Collections.Generic;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.Models.Application;

namespace Color_Chan.Discord.Core.Common.API.DataModels.Application;

/// <inheritdoc cref="IDiscordApplicationCommand" />
public record DiscordApplicationCommandData
{
    /// <inheritdoc cref="IDiscordApplicationCommand.Id" />
    [JsonPropertyName("id")]
    public ulong Id { get; init; }

    /// <inheritdoc cref="IDiscordApplicationCommand.ApplicationId" />
    [JsonPropertyName("application_id")]
    public ulong ApplicationId { get; init; }

    /// <inheritdoc cref="IDiscordApplicationCommand.GuildId" />
    [JsonPropertyName("guild_id")]
    public ulong? GuildId { get; init; }

    /// <inheritdoc cref="IDiscordApplicationCommand.Name" />
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <inheritdoc cref="IDiscordApplicationCommand.Description" />
    [JsonPropertyName("description")]
    public string Description { get; init; } = null!;

    /// <inheritdoc cref="IDiscordApplicationCommand.Options" />
    [JsonPropertyName("options")]
    public IEnumerable<DiscordApplicationCommandOptionData>? Options { get; init; }

    /// <inheritdoc cref="IDiscordApplicationCommand.DefaultMemberPermissions" />
    [JsonPropertyName("default_member_permissions")]
    public DiscordPermission? DefaultMemberPermissions { get; init; }

    /// <inheritdoc cref="IDiscordApplicationCommand.Contexts" />
    [JsonPropertyName("contexts")]
    public IReadOnlyList<DiscordInteractionContextType>? Contexts { get; init; }

    /// <inheritdoc cref="IDiscordApplicationCommand.IntegrationTypes" />
    [JsonPropertyName("integration_types")]
    public IReadOnlyList<DiscordApplicationIntegrationType>? IntegrationTypes { get; init; }

    /// <inheritdoc cref="IDiscordApplicationCommand.IsNsfw" />
    [JsonPropertyName("nsfw")]
    public bool? IsNsfw { get; init; }
}