# CLAUDE.md

## Project

Color-Chan.Discord is a .NET 11 Discord library for interactions over HTTP webhooks (slash commands, message components).
It is built mainly for the Color-Chan color-role bot, but it is a general-purpose library that other bots use as well.
Keep public APIs generic: no Color-Chan-bot-specific logic in the library.

## Layout

- `src/Color-Chan.Discord.Core`: models, interfaces and shared types
- `src/Color-Chan.Discord.Rest`: the Discord REST API client (Polly retries, rate limiting)
- `src/Color-Chan.Discord.Caching`: memory and Redis caching
- `src/Color-Chan.Discord.Commands`: the slash command and component framework
- `src/Color-Chan.Discord`: the ASP.NET integration (`AddColorChanDiscord`, `UseColorChanDiscord`, interaction endpoint)
- `samples/`: example bots
- `tests/`: NUnit tests (FluentAssertions, Moq), plus benchmarks in `tests/benchmarks`
- `docs/`: the docfx documentation site

## Commands

- Build: `dotnet build`
- Test: `dotnet test`
- CI (`.github/workflows/dotnet.yml`) runs restore, a Release build and the tests

## Conventions

- Each project is published as a separate NuGet package; keep them modular
- Nullable reference types are enabled everywhere
- Public APIs need XML doc comments (they are used to generate the documentation)
- Follow `.editorconfig`
- Versioning follows SemVer
