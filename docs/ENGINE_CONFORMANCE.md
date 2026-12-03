# Engine Conformance Suite (`Sudoku.EngineConformance.Tests`)

## Purpose

`tests/Sudoku.EngineConformance.Tests` provides an objective, paradigm-neutral definition of correctness for every `ISudokuEngine` implementation in the repository (`Sudoku.Imperative` and `Sudoku.Functional`). Passing the entire conformance suite—and agreeing pairwise on all test inputs—is a required precondition before comparing the Imperative C# and Functional F# paradigms.

All tests interact with engines strictly through the public `ISudokuEngine` contract documented in `docs/CONTRACT.md`.

## What the Suite Covers

- **`IsValidMove`**: valid digits in empty cells, row/column/box-only conflicts, ignoring a cell's own current content, `0` always returning `true`, and input immutability.
- **`GetConflicts`**: solved and empty boards returning empty, row and box-only duplicates, cells conflicting in multiple units appearing once, strict row-major order, and input immutability.
- **`IsComplete`**: solved grids, missing cells, row swaps breaking columns/boxes, empty boards, and input immutability.
- **`Solve`**: exact solution of the classic puzzle, already-solved boards returning a distinct copy, empty boards yielding valid solutions, duplicate-digit and consistent unsolvable boards returning `Solved = false` with unchanged copies, repeated calls producing identical results, and input immutability.
- **Exact Contract Exceptions**: `ArgumentNullException` (`board == null`), `ArgumentException` (non-9x9 dimensions or cell values outside `0..9`), and `ArgumentOutOfRangeException` (`row`/`col` outside `0..8` or `value` outside `0..9` on `IsValidMove`).
- **300-Board Randomized Oracle Cross-Check**: compares `GetConflicts`, `IsComplete`, and `IsValidMove` against an independent LINQ/`HashSet` oracle using seed `12345`.
- **All 15 `PuzzleBank` Puzzles**: verifies conflict-free start, `IsComplete == false`, unique solution match, preserved givens, and `IsComplete == true` on the solved result.
- **Cross-Engine Pairwise Agreement**: compares every pair of registered engines across all 15 bank puzzles and 300 randomized boards (passes trivially when fewer than two engines are registered).

## Registering `Sudoku.Functional` (`Gamal`)

To participate in the conformance and cross-engine checks, the F# engine must expose a **`public` class with a parameterless constructor implementing `Sudoku.Contracts.ISudokuEngine`** (for example, `FunctionalEngine`).

Register it in `tests/Sudoku.EngineConformance.Tests` in three steps:

1. Add a `<ProjectReference>` to `src/Sudoku.Functional/Sudoku.Functional.fsproj`:
   ```bash
   dotnet add tests/Sudoku.EngineConformance.Tests/Sudoku.EngineConformance.Tests.csproj reference src/Sudoku.Functional/Sudoku.Functional.fsproj
   ```
2. Add `"Functional"` to `EngineRegistry.AllNames` in `tests/Sudoku.EngineConformance.Tests/EngineRegistry.cs`.
3. Add `case "Functional": return new FunctionalEngine();` (importing `Sudoku.Functional`) in `EngineRegistry.Create(string name)`.

Then run `dotnet test` from the repository root to verify full conformance and cross-engine agreement.
