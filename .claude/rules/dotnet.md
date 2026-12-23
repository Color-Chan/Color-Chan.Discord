---
paths:
  - "**/*.cs"
---

# .NET Rules

## Conventions

- Use `PascalCase` for class, method, property, and namespace names.
- Use `camelCase` for local variables and method parameters.

## Design principles

- **SOLID**
  - Single responsibility: one reason to change per class, e.g. one handler, one mapper, one loader. Split a class once it does two things.
  - Open/closed: add behaviour with new classes and registrations, not with a growing `switch` on a type or kind.
  - Liskov: an implementation honours the whole contract of its interface; no `NotSupportedException` for members it doesn't feel like implementing.
  - Interface segregation: small, focused interfaces; a consumer depends only on what it uses.
  - Dependency inversion: depend on interfaces, never on implementations. No static helper classes with logic; put the logic behind an interface so
    it can be injected and tested. Static extension methods are fine for pure mapping and service registration.
- **KISS / YAGNI**
  - Write the simplest thing that works. No speculative abstractions, generic base classes, options or extension points until a second use needs them.
  - No defensive checks for what the framework or the type system already guarantees.
  - Prefer plain, readable code over clever code; three similar lines beat a premature helper.
- Composition over inheritance; interfaces over base classes.
- Law of Demeter: talk to your direct collaborators; avoid chains like `order.Customer.Address.City.Name`.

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

## Comments and XML docs

- Only comment the non-obvious: why something exists, or a contract the caller can't see. No comments that restate the name or the code.
- Public APIs always need XML docs, because the documentation site is generated from them. Make them say more than the name does.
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
