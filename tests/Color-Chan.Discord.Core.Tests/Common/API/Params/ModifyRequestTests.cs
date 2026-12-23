using System.Collections.Generic;
using System.Text.Json;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Guild;
using Color_Chan.Discord.Core.Common.API.DataModels.Message;
using Color_Chan.Discord.Core.Common.API.Params.Application;
using Color_Chan.Discord.Core.Common.API.Params.Channel;
using Color_Chan.Discord.Core.Common.API.Params.Guild;
using Color_Chan.Discord.Core.Common.API.Params.Webhook;
using Color_Chan.Discord.Core.Extensions;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.API.Params;

[TestFixture]
public class ModifyRequestTests
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions().RegisterJsonOptions();

    [TestCaseSource(nameof(GetRequests))]
    public void Should_only_write_set_values(object request, string expected)
    {
        // Act
        var json = JsonSerializer.Serialize(request, request.GetType(), Options);

        // Assert
        json.ShouldBe(expected);
    }

    private static IEnumerable<TestCaseData> GetRequests()
    {
        // Nothing is set.
        yield return Case(new DiscordModifyGuild(), "{}");
        yield return Case(new DiscordModifyGuildMember(), "{}");
        yield return Case(new DiscordModifyCurrentMember(), "{}");
        yield return Case(new DiscordEditChannelMessage(), "{}");
        yield return Case(new DiscordEditWebhookMessage(), "{}");
        yield return Case(new DiscordCreateGuildRole(), "{}");
        yield return Case(new DiscordCreateApplicationCommand { Name = "a", Description = "b" }, """{"name":"a","description":"b"}""");

        // A single value is set.
        yield return Case(new DiscordModifyGuild { Name = "new" }, """{"name":"new"}""");
        yield return Case(new DiscordModifyGuild { OwnerId = 1 }, """{"owner_id":"1"}""");
        yield return Case(new DiscordModifyGuild { VerificationLevel = DiscordGuildVerificationLevel.None }, """{"verification_level":0}""");
        yield return Case(new DiscordModifyGuildMember { IsMuted = false }, """{"mute":false}""");
        yield return Case(new DiscordModifyGuildMember { RoleIds = new List<ulong> { 1 } }, """{"roles":["1"]}""");
        yield return Case(new DiscordModifyCurrentMember { Bio = "new" }, """{"bio":"new"}""");
        yield return Case(new DiscordEditChannelMessage { Flags = DiscordMessageFlags.SuppressEmbeds }, """{"flags":4}""");
        yield return Case(new DiscordEditWebhookMessage { Content = "new" }, """{"content":"new"}""");
        yield return Case(new DiscordCreateGuildRole { Permissions = DiscordPermission.None }, """{"permissions":"0"}""");
        yield return Case(
            new DiscordCreateApplicationCommand { Name = "a", Description = "b", DefaultMemberPermissions = DiscordPermission.None },
            """{"name":"a","description":"b","default_member_permissions":"0"}"""
        );

        // A value is cleared.
        yield return Case(new DiscordModifyGuild { AfkChannelId = null }, """{"afk_channel_id":null}""");
        yield return Case(new DiscordModifyGuildMember { CommunicationDisabledUntil = null }, """{"communication_disabled_until":null}""");
        yield return Case(new DiscordModifyGuildMember { ChannelId = null }, """{"channel_id":null}""");
        yield return Case(new DiscordModifyCurrentMember { Nick = null, Avatar = null }, """{"nick":null,"avatar":null}""");
        yield return Case(new DiscordEditChannelMessage { Content = null, Embeds = null }, """{"content":null,"embeds":null}""");
        yield return Case(new DiscordEditWebhookMessage { Content = null, Embeds = null }, """{"content":null,"embeds":null}""");
        yield return Case(
            new DiscordCreateApplicationCommand { Name = "a", Description = "b", DefaultMemberPermissions = null, Contexts = null },
            """{"name":"a","description":"b","default_member_permissions":null,"contexts":null}"""
        );
    }

    private static TestCaseData Case(object request, string expected)
    {
        return new TestCaseData(request, expected).SetArgDisplayNames(request.GetType().Name, expected);
    }
}