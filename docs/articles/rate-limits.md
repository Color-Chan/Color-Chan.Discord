# Rate limits

`[UserRateLimit]` and `[GuildRateLimit]` limit how often an interaction can be used. Both live in
`Color_Chan.Discord.Commands.Attributes.ProvidedRequirements`. Put them on a module to limit all of its interactions, or
on a single method.

```csharp
[UserRateLimit(2, 10)]  // 2 uses every 10 seconds per user
[GuildRateLimit(20, 60)] // 20 uses every 60 seconds per guild (DMs are not limited)
public class PongCommands : SlashCommandModule
{
    [SlashCommand("ping", "Ping Pong!")]
    public Task<Result<IDiscordInteractionResponse>> PongAsync()
    {
        return Task.FromResult(FromSuccess("Pong!"));
    }
}
```

The limits are counted by the registered `IRateLimitStore`. Without Redis this is an in-memory store. With Redis
configured, every check and refund runs as one atomic Redis script, so the limits stay exact when the bot runs on
several machines that share one Redis.

## Failed interactions

A use counts as soon as the rate limit check passes, before your method runs. By default, failed interactions still
count. This keeps long-running or expensive interactions limited even when they fail.

Set `RefundOnFailure = true` to give the use back when the interaction fails:

```csharp
[UserRateLimit(2, 10, RefundOnFailure = true)] // failures don't count
[UserRateLimit(1, 300)]                        // failures still count
```

An interaction fails when:

- the method returns an unsuccessful `Result`,
- the method throws an exception, or
- another requirement that runs after the rate limit is not met or throws an exception, for example a second rate
  limit or a permission check.

A refund does not change when the rate limit resets. A use is only given back to the window it was taken from, and
only once: when that window has already ended, nothing is given back.

## Undoing side effects in your own requirements

Custom requirements can override `InteractionRequirementAttribute.OnInteractionFailedAsync` to undo what
`CheckRequirementAsync` did. It is called on each requirement that passed when the interaction fails, in the same cases
as above. The default implementation does nothing, and exceptions it throws are logged without changing the response.

```csharp
public class UseTokenAttribute : InteractionRequirementAttribute
{
    public override async Task<Result> CheckRequirementAsync(IInteractionContext context, IServiceProvider services)
    {
        var tokens = services.GetRequiredService<ITokenService>();
        var used = await tokens.TryUseAsync(context.User.Id).ConfigureAwait(false);
        return used ? Result.FromSuccess() : Result.FromError(new ErrorResult("No tokens left."));
    }

    public override async Task OnInteractionFailedAsync(IInteractionContext context, IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var tokens = services.GetRequiredService<ITokenService>();
        await tokens.RefundAsync(context.User.Id).ConfigureAwait(false);
    }
}
```

`ITokenService` stands in for your own service.
