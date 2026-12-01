# Contributing Guidelines

This repository is maintained collaboratively by `Nagah` and `Gamal`. Follow these rules to keep both implementations compatible and `main` clean.

## Ownership Boundaries

Each contributor edits **only their own folders**:

- `src/Sudoku.Imperative/` — `Nagah` (must follow `docs/IMPERATIVE_RULES.md`)
- `src/Sudoku.Functional/` — `Gamal`
- Shared UI project (once added) — `Nagah`
- `src/Sudoku.Contracts/` — Shared; **changes require approval from both `Nagah` and `Gamal`**

Do not modify files inside your teammate's engine folder unless explicitly requested in a review.

## Branching & Pull Requests

- **`main` must always build** cleanly (`dotnet build` with zero warnings and zero errors) and pass tests (`dotnet test`).
- **All changes go through Pull Requests** into `main`—do not push work directly to `main`.
- Any Pull Request touching `src/Sudoku.Contracts/` must be reviewed and approved by **both owners**.

### Branch Naming

Prefix every branch with the area it modifies:

- `imperative/<short-description>` — changes in `Sudoku.Imperative` or its tests
- `functional/<short-description>` — changes in `Sudoku.Functional` or its tests
- `ui/<short-description>` — changes in the shared C# GUI
- `docs/<short-description>` — documentation or repository setup updates

## Commit Message Style

Write commit messages as a **short imperative sentence** (present tense, capitalized, no trailing period):

- `Add imperative IsValidMove implementation`
- `Implement functional backtracking solver`
- `Document contract immutability rules`

## Before Opening a Pull Request

1. Verify you are using the pinned SDK (`dotnet --version` matches `global.json`).
2. Run `dotnet build` and ensure **0 warnings and 0 errors**.
3. Run `dotnet test` (once test projects exist) and ensure all tests pass.
4. Confirm you only edited files within your owned folder (or coordinated explicitly if touching `src/Sudoku.Contracts/`).
