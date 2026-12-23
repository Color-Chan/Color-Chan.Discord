using System;
using System.Linq;
using System.Threading.Tasks;
using Color_Chan.Discord.Caching.Services.Implementations;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Caching.Tests.Services.Implementations;

[TestFixture]
public class KeyedLockTests
{
    [Test]
    public async Task LockAsync_should_not_keep_locks_that_are_released()
    {
        // Arrange
        var keyedLock = new KeyedLock();

        // Act
        await Parallel.ForAsync(
            0,
            10_000,
            async (i, _) =>
            {
                using var firstLock = await keyedLock.LockAsync($"unique-{i}");
                using var secondLock = await keyedLock.LockAsync($"shared-{i % 5}");
            }
        );

        // Assert
        keyedLock.Count.ShouldBe(0);
    }

    [Test]
    public async Task LockAsync_should_only_allow_one_user_per_key()
    {
        // Arrange
        var keyedLock = new KeyedLock();
        var users = 0;
        var maxUsers = 0;

        // Act
        await Task.WhenAll(Enumerable.Range(0, 200).Select(_ => Task.Run(UseLockAsync)));

        // Assert
        maxUsers.ShouldBe(1);
        keyedLock.Count.ShouldBe(0);

        async Task UseLockAsync()
        {
            using var keyLock = await keyedLock.LockAsync("key");
            users++;
            maxUsers = Math.Max(maxUsers, users);
            await Task.Yield();
            users--;
        }
    }

    [Test]
    public async Task LockAsync_should_not_wait_for_other_keys()
    {
        // Arrange
        var keyedLock = new KeyedLock();
        using var firstLock = await keyedLock.LockAsync("first");

        // Act
        using var secondLock = await keyedLock.LockAsync("second").WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        keyedLock.Count.ShouldBe(2);
    }
}