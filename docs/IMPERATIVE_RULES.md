# Imperative Paradigm Rules (`Sudoku.Imperative`)

All source code inside the `Sudoku.Imperative` project must follow a strict imperative programming style in C#. These constraints ensure a clear contrast with the functional F# implementation while satisfying the shared `ISudokuEngine` contract.

## Allowed

- **Mutable variables**: local variables, counters, flags, and indices updated over time.
- **Explicit loops**: `for`, `while`, and `do`/`while` loops using index or condition control.
- **In-place array modification**: mutating elements of internal working arrays (such as a working `int[,]` board, lookup tables, or explicit stack buffers).
- **Assignment**: direct variable, field, and array-element assignment (`=`, `+=`, `++`, etc.).
- **Static helper methods with side effects**: `private static` procedural helpers that operate on and mutate internal working data passed into them.

## Forbidden

- **LINQ (`System.Linq`)**: no `using System.Linq;`, no query expressions (`from ... select ...`), and no LINQ extension methods (`Where`, `Select`, `Any`, `All`, `Count`, `ToArray`, etc.). `<ImplicitUsings>disable</ImplicitUsings>` is configured in `Sudoku.Imperative.csproj` to prevent implicit `System.Linq` imports.
- **Lambdas**: no lambda expressions (`x => ...`) or anonymous methods (`delegate { ... }`).
- **Delegates**: no `Func<...>`, `Action<...>`, `Predicate<...>`, or custom delegate types.
- **Local functions**: no methods declared inside other methods.
- **`foreach` over LINQ results**: do not iterate over LINQ sequences or deferred queries; use explicit `for` or `while` loops.
- **Recursion**: no direct or indirect self-calling methods. The Sudoku solver **must be iterative** (for example, using explicit stack arrays and loop-based backtracking).
- **Unnecessary OOP**: no inheritance hierarchies, abstract base classes, polymorphic strategy trees, or design patterns. Keep `ImperativeEngine` as a straightforward implementation of `ISudokuEngine`.

## Input Immutability at the Public API

- **Never mutate the caller's input `board`**: none of the `ISudokuEngine` methods (`IsValidMove`, `GetConflicts`, `IsComplete`, `Solve`) may modify the `int[,]` array passed in by the caller.
- **Work on an internal copy**: whenever an algorithm needs to mutate board state (such as `Solve`), copy the input `int[,]` into a newly allocated internal working array first and perform all in-place modifications exclusively on that copy.
- If a board is unsolvable, `Solve` must still return a newly allocated unchanged copy of the input board (never `null` and never the caller's original array reference if mutation could later occur—returning a fresh copy keeps caller state isolated).
- **Block bodies and index loops**: all methods in `Sudoku.Imperative` use block bodies (no expression-bodied members), and `foreach` is not used (plain `for`/`while` loops only).
