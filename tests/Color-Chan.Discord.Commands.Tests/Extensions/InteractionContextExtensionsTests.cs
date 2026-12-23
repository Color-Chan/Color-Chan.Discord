using System;
using Color_Chan.Discord.Commands.Extensions;
using Color_Chan.Discord.Commands.Models.Contexts;
using Color_Chan.Discord.Core.Common.API.DataModels.Entitlement;
using Color_Chan.Discord.Rest.Models.Entitlement;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Extensions;

[TestFixture]
public class InteractionContextExtensionsTests
{
    private const ulong SkuId = 999;

    [Test]
    public void HasActiveEntitlement_should_be_false_without_entitlements()
    {
        // Act & Assert
        new InteractionContext().HasActiveEntitlement(SkuId).ShouldBeFalse();
    }

    [TestCase(null)]
    [TestCase(5UL)]
    public void HasActiveEntitlement_should_ignore_other_skus(ulong? subscriptionId)
    {
        // Arrange
        var context = CreateContext(new DiscordEntitlementData { SkuId = 111, SubscriptionId = subscriptionId }, -1, 1);

        // Act & Assert
        context.HasActiveEntitlement(SkuId).ShouldBeFalse();
    }

    [TestCase(null, null, true)]
    [TestCase(-1, null, true)]
    [TestCase(null, 1, true)]
    [TestCase(-1, 1, true)]
    [TestCase(-2, -1, false)]
    [TestCase(null, -1, false)]
    [TestCase(1, 2, false)]
    [TestCase(1, null, false)]
    public void HasActiveEntitlement_should_check_the_dates(int? startsInDays, int? endsInDays, bool expected)
    {
        // Arrange
        var purchase = CreateContext(new DiscordEntitlementData { SkuId = SkuId }, startsInDays, endsInDays);
        var subscription = CreateContext(new DiscordEntitlementData { SkuId = SkuId, SubscriptionId = 5 }, startsInDays, endsInDays);

        // Act & Assert
        purchase.HasActiveEntitlement(SkuId).ShouldBe(expected);
        subscription.HasActiveEntitlement(SkuId).ShouldBe(expected);
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public void HasActiveEntitlement_should_ignore_deleted_and_consumed_entitlements(bool deleted, bool consumed)
    {
        // Arrange
        var context = CreateContext(new DiscordEntitlementData { SkuId = SkuId, Deleted = deleted, Consumed = consumed }, -1, 1);

        // Act & Assert
        context.HasActiveEntitlement(SkuId).ShouldBeFalse();
    }

    private static InteractionContext CreateContext(DiscordEntitlementData entitlement, int? startsInDays, int? endsInDays)
    {
        var now = DateTimeOffset.UtcNow;
        entitlement.StartsAt = startsInDays is null ? null : now.AddDays(startsInDays.Value);
        entitlement.EndsAt = endsInDays is null ? null : now.AddDays(endsInDays.Value);
        return new InteractionContext { Entitlements = [new DiscordEntitlement(entitlement)] };
    }
}