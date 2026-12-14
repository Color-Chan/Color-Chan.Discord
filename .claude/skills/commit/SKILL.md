# Git Commit Skill

Create well-formatted git commits following conventional commit standards.

## Behavior

1. Analyze staged changes with `git diff --staged`
    1. Stage all changes if nothing has been staged
2. Generate a conventional commit message
    1. Never add yourself as a co-author
    2. Commit messages should be in English 
    3. Only add a description when absolutely necessary
3. Create the commit with proper formatting

## Commit Format

```
<type>: <description>

[optional body]

[optional footer]
```

## Types

- feat: New feature
- fix: Bug fix
- docs: Documentation changes
- style: Code style changes
- refactor: Code refactoring
- test: Adding or modifying tests
- chore: Maintenance tasks

## Example Output

```
feat: add password reset functionality

- Add forgot password form
- Implement email verification flow
- Add password reset endpoint
```
