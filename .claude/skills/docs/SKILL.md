---
name: docs
description: Write or update the Color-Chan.Discord documentation, which covers DocFX articles, migration guides, the docs home page and XML doc comments on public APIs. Use when a change affects public behaviour or the user asks for docs.
---

# Docs Skill

Color-Chan.Discord is built mainly for the Color-Chan color-role bot, but the docs are for any bot developer.
Write for them and leave out Color-Chan bot internals.

## Where docs live

- `docs/index.md`: the docs home page. Keep it in sync with `.github/README.md` when either one changes.
- `docs/articles/`: guides. Add every new article to `docs/articles/toc.yml`.
- `docs/articles/migration/vX.md`: a migration guide for each major version.
- API reference: DocFX generates it from the XML doc comments in `src/`. Never edit `docs/obj` or `docs/_site`.

## Behavior

1. Work out what changed for library users (a new feature, a breaking change, a new option).
2. Update the XML doc comments on any public APIs you touch, using the multi-line format from `.claude/rules/dotnet.md`.
3. For a breaking change, add it to the migration guide for the next major version. Give a short reason, a before/after
   table or code sample, and the namespace of any new types. Use `docs/articles/migration/v6.md` as the model.
4. For a new feature, add or extend an article, or the Usage section of `docs/index.md`.
5. Keep it short and concrete. Write plain English, and make C# samples compile and use `.ConfigureAwait(false)`.

## Preview

Run from the repo root:

```sh
docker build -f docs/Dockerfile -t color-chan-docs .
docker run --rm -p 8080:8080 color-chan-docs
```

Then open http://localhost:8080.
