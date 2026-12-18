---
paths:
  - "**/*.cs"
---

# .NET Rules

## Conventions

- Use `PascalCase` for class, method, property, and namespace names.
- Use `camelCase` for local variables and method parameters.
- Use SOLID principles for class design.
- Also remember KISS (Keep It Simple, Stupid).
- DRY (Don't Repeat Yourself) — avoid code duplication by creating reusable methods or classes. But don't over-engineer; avoid creating abstractions that are not needed. Sometimes duplication is
  better than a bad abstraction.
- Composition over inheritance — prefer to compose objects with interfaces rather than relying on inheritance hierarchies.

## Async

- Async all the way — never `.Result`, `.Wait()`, or `.GetAwaiter().GetResult()`.
- Accept and forward `CancellationToken` in every async method.
- Suffix async methods with `Async`.
- Always await the task, never return it directly unless required.
- Do use `.ConfigureAwait(false)`, for all code. This is a project only contains library code.

## Contracts

- Validate input at the boundary; reject invalid requests with 400.
- Use correct status codes: 201 + Location on create, 204 on delete.

## Dependencies

- Constructor injection only — no service locator.
- Use `IHttpClientFactory`; never `new HttpClient()`.

## Config & Security

- Bind config via `IOptions<T>`; no `IConfiguration["key"]` scattered in code.
- Secrets come from user-secrets or environment, never `appsettings.json`.
- Endpoints require `[Authorize]` unless explicitly public.
- Never log secrets, tokens, or PII.

## Code

- Nullable reference types enabled; don't silence with `!`.
- Use `ILogger<T>` with structured templates — no `Console.WriteLine`.
- No `catch` blocks that swallow exceptions silently.
- All classes, interfaces, records etc should be in their own `*.cs` files. never embed multiple in a single file.
- Avoid using `=>` for multi-line methods or for methods with complex single line expressions; use `{ }` instead.

## XML docs

- XML documentation should never be on a single line; always use multi-line format. For example, use:
  ```csharp
  /// <summary>
  ///     This is a summary.
  /// </summary>
  ```
  instead of:
  ```csharp
  /// <summary>This is a summary.</summary>
  ```
