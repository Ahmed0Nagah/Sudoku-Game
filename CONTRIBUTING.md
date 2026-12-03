# Contributing Guidelines

This repository is maintained collaboratively by `Nagah` and `Gamal`. Follow these rules to keep both implementations compatible and `main` clean.

## Ownership Boundaries

Each person edits **only their own folders**:

- `src/Sudoku.Imperative/`, `src/Sudoku.Game/`, `src/Sudoku.UI/` (once added), `tests/Sudoku.Imperative.Tests/`, and `tests/Sudoku.Game.Tests/` — `Nagah` (`Sudoku.Imperative` must follow `docs/IMPERATIVE_RULES.md`)
- `src/Sudoku.Functional/` (and its tests) — `Gamal`
- `src/Sudoku.Contracts/` and `tests/Sudoku.EngineConformance.Tests/` — **Shared**; **changes require approval from both `Nagah` and `Gamal`**

Do not modify files outside your owned folders unless updating shared folders with approval from both owners.

## Branching & Pull Requests

- **`main` must always build** cleanly (`dotnet build` with zero warnings and zero errors) and pass tests (`dotnet test`).
- **All changes go through Pull Requests** into `main`—do not push work directly to `main`.
- Any Pull Request touching `src/Sudoku.Contracts/` or `tests/Sudoku.EngineConformance.Tests/` must be reviewed and approved by **both owners**.

### Branch Naming

Prefix every branch with the area it modifies:

- `imperative/<short-description>` — changes in `Sudoku.Imperative` or its tests
- `functional/<short-description>` — changes in `Sudoku.Functional` or its tests
- `game/<short-description>` — changes in `Sudoku.Game` or its tests
- `ui/<short-description>` — changes in `Sudoku.UI`
- `tests/<short-description>` — changes in `Sudoku.EngineConformance.Tests`
- `docs/<short-description>` — documentation or repository setup updates

## Commit Message Style

Write commit messages as a **short imperative sentence** (present tense, capitalized, no trailing period):

- `Add imperative IsValidMove implementation`
- `Implement functional backtracking solver`
- `Document contract immutability rules`

## Before Opening a Pull Request

1. Verify you are using the pinned SDK (`dotnet --version` matches `global.json`).
2. Run `dotnet build` and ensure **0 warnings and 0 errors**.
3. Run `dotnet test` and ensure all tests pass.
4. Confirm you edited only your own folders (or obtained approval from both owners if touching `src/Sudoku.Contracts/` or `tests/Sudoku.EngineConformance.Tests/`).
