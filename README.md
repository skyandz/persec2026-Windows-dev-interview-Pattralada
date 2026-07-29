# Persec Windows Developer Pre-Interview — C#

This solution contains six independent C# Console applications and six xUnit test projects.

## Project structure

```text
persec2026-Windows-dev-interview-Pattralada
├── Question1
├── Question1.Tests
├── Question2
├── Question2.Tests
├── Question3
├── Question3.Tests
├── Question4
├── Question4.Tests
├── Question5
├── Question5.Tests
├── Question6
├── Question6.Tests
└── PersecInterview.sln
```

Each answer project separates the console input/output in `Program.cs`
from the testable problem logic in a separate class.

## Restore and build

Run these commands from the folder containing `PersecInterview.sln`:

```bash
dotnet restore
dotnet build
```

## Run all unit tests

```bash
dotnet test
```

The test projects contain the examples from the interview document and
additional boundary cases.

## Run one question

Examples:

```bash
dotnet run --project Question1
dotnet run --project Question4
```

## Important assumptions

### Question 4 — Roman numerals

The implementation uses standard Roman numeral notation and supports
integers from 1 through 3999.

### Question 6 — Tribonacci

The document allows 0-3 seed values. This solution uses the following
assumptions:

- An empty seed starts from zero.
- Before three values exist, the next value is the sum of all currently
  available previous values.
- A requested count of zero returns an empty array.
