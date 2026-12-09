---
paths:
  - "**/*Tests.cs"
  - "**/*Test.cs"
---

# Unit Tests

## Test framework

- NUnit should be used as the test framework for all unit tests.
- MOQ should be used for mocking dependencies in unit tests.
- Shouldly assertions should be used for better readability and error messages, keep the error messages short and clear.

## Naming conventions

- Test class names should end with `Tests`, for example: `CalculatorTests`.

## Test Structure

- Each test should have three sections: Arrange, Act, and Assert.
