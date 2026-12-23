using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;
using Color_Chan.Discord.Core.Common.Models;

namespace Color_Chan.Discord.Core.Common.API.Params.Guild;

/// <summary>
///     Represents a discord Modify Guild API request model.
///     Docs: https://docs.discord.com/developers/resources/guild#modify-guild
/// </summary>
public class DiscordModifyGuild
{
    /// <summary>
    ///     Guild name (2-100 characters, excluding trailing and leading whitespace).
    /// </summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string> Name { get; init; }

    /// <summary>
    ///     Icon hash.
    /// </summary>
    [JsonPropertyName("icon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Icon { get; init; }

    /// <summary>
    ///     Splash hash.
    /// </summary>
    [JsonPropertyName("splash")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Splash { get; init; }

    /// <summary>
    ///     Discovery splash hash; only present for guilds with the "DISCOVERABLE" feature.
    /// </summary>
    [JsonPropertyName("discovery_splash")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> DiscoverySplash { get; init; }

    /// <summary>
    ///     Id of owner.
    /// </summary>
    [JsonPropertyName("owner_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<ulong> OwnerId { get; init; }

    /// <summary>
    ///     Voice region id for the guild (deprecated).
    /// </summary>
    /// <remarks>
    ///     This field is deprecated and will be removed in v9 and is replaced by rtc_region.
    /// </remarks>
    [Obsolete("This field is deprecated and will be removed in v9 and is replaced by rtc_region")]
    [JsonPropertyName("region")]
    public string? Region { get; set; }

    /// <summary>
    ///     Id of afk channel.
    /// </summary>
    [JsonPropertyName("afk_channel_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<ulong?> AfkChannelId { get; set; }

    /// <summary>
    ///     Afk timeout in seconds.
    /// </summary>
    [JsonPropertyName("afk_timeout")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<int> AfkTimeout { get; set; }

    /// <summary>
    ///     Verification level required for the guild.
    /// </summary>
    [JsonPropertyName("verification_level")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<DiscordGuildVerificationLevel?> VerificationLevel { get; set; }

    /// <summary>
    ///     Default message notifications level.
    /// </summary>
    [JsonPropertyName("default_message_notifications")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<DiscordGuildDefaultMessageNotificationLevel?> DefaultMessageNotifications { get; set; }

    /// <summary>
    ///     Explicit content filter level.
    /// </summary>
    [JsonPropertyName("explicit_content_filter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<DiscordGuildExplicitContentFilterLevel?> ExplicitContentFilter { get; set; }

    /// <summary>
    ///     Enabled guild features.
    /// </summary>
    [JsonPropertyName("features")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<IEnumerable<string>> Features { get; set; }

    /// <summary>
    ///     The id of the channel where guild notices such as welcome messages and boost events are posted.
    /// </summary>
    [JsonPropertyName("system_channel_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<ulong?> SystemChannelId { get; set; }

    /// <summary>
    ///     The system channel flags.
    /// </summary>
    [JsonPropertyName("system_channel_flags")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<DiscordSystemChannelFlags> SystemChannelFlags { get; set; }

    /// <summary>
    ///     The id of the channel where Community guilds can display rules and/or guidelines.
    /// </summary>
    [JsonPropertyName("rules_channel_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<ulong?> RulesChannelId { get; set; }

    /// <summary>
    ///     The description of a Community guild.
    /// </summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Description { get; set; }

    /// <summary>
    ///     Banner hash.
    /// </summary>
    [JsonPropertyName("banner")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Banner { get; set; }

    /// <summary>
    ///     The preferred locale of a Community guild; used in server discovery and notices from Discord; defaults to "en-US".
    /// </summary>
    [JsonPropertyName("preferred_locale")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> PreferredLocale { get; set; }

    /// <summary>
    ///     The id of the channel where admins and moderators of Community guilds receive notices from Discord.
    /// </summary>
    [JsonPropertyName("public_updates_channel_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<ulong?> PublicUpdatesChannelId { get; set; }
}