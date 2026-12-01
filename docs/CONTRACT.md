# Shared Contract (`Sudoku.Contracts`)

This document describes the shared contract defined in `src/Sudoku.Contracts/` (namespace `Sudoku.Contracts`). Both the imperative C# engine (`Sudoku.Imperative`), the functional F# engine (`Sudoku.Functional`), and the shared C# GUI depend on these exact types and semantics.

## Governance Rule

`src/Sudoku.Contracts/` is shared between `Nagah` and `Gamal`. **Any change to `Sudoku.Contracts` requires the agreement and approval of both owners** before merging.

## Board Representation

- **Type:** `int[,]` (9x9 two-dimensional array)
- **Indexing:** `[row, col]` with zero-based indices from `0` to `8`
- **Values:**
  - `0` represents an empty cell
  - `1`–`9` represent placed digits

## Input Immutability Rule

**No method on `ISudokuEngine` may modify its input `board` array.**

Any engine operation that mutates state internally (such as solving) must allocate and work on a copy of the input array, leaving the caller's `int[,]` unchanged.

## Contract Types

### `CellPosition`

Defined in `src/Sudoku.Contracts/CellPosition.cs` as:

```csharp
public readonly record struct CellPosition(int Row, int Col);
```

- Immutable coordinate of a cell on a 9x9 Sudoku board.
- `Row`: zero-based row index (`0` to `8`).
- `Col`: zero-based column index (`0` to `8`).

### `SolveResult`

Defined in `src/Sudoku.Contracts/SolveResult.cs` as an immutable `public sealed class SolveResult`:

- `bool Solved { get; }` — `true` if a valid solution was found; otherwise `false`.
- `int[,] Board { get; }` — the resulting 9x9 board (`[row, col]` from `0`, `0` = empty). This property is **never `null`**:
  - When `Solved` is `true`, it contains the solved copy of the board.
  - When unsolvable (`Solved` is `false`), it contains an unchanged copy of the input board.
- Constructor: `public SolveResult(bool solved, int[,] board)` — throws `ArgumentNullException` if `board` is `null`.

### `ISudokuEngine`

Defined in `src/Sudoku.Contracts/ISudokuEngine.cs` as `public interface ISudokuEngine` with four methods:

#### `bool IsValidMove(int[,] board, int row, int col, int value)`

Determines whether placing `value` at `(row, col)` is valid according to Sudoku row, column, and 3x3 box rules.

- `board`: the 9x9 Sudoku board (`[row, col]`, `0` = empty). Must not be modified.
- `row`: zero-based row index (`0` to `8`).
- `col`: zero-based column index (`0` to `8`).
- `value`: candidate digit (`1` to `9`), or `0` to represent clearing the cell.
- **Returns:**
  - `true` if `value` is `0` (clearing the cell is always valid).
  - `true` if placing `value` (`1`–`9`) at `(row, col)` creates no duplicate in its row, column, or 3x3 box while ignoring the cell's current content.
  - `false` if placing `value` (`1`–`9`) creates a duplicate in its row, column, or 3x3 box (never used to indicate invalid input; invalid arguments throw as specified below).

#### `CellPosition[] GetConflicts(int[,] board)`

Finds all non-empty cells on the board that participate in a duplicate in any row, column, or 3x3 box.

- `board`: the 9x9 Sudoku board (`[row, col]`, `0` = empty). Must not be modified.
- **Returns:** an array of `CellPosition` values for all non-empty cells involved in a duplicate.

#### `bool IsComplete(int[,] board)`

Determines whether the board is completely filled and satisfies all Sudoku rules.

- `board`: the 9x9 Sudoku board (`[row, col]`, `0` = empty). Must not be modified.
- **Returns:** `true` if every cell contains a digit from `1` to `9` and there are no duplicates in any row, column, or 3x3 box; `false` if any cell is `0` or the board contains duplicates (never used to indicate invalid input; invalid arguments throw as defined below).

#### `SolveResult Solve(int[,] board)`

Attempts to solve the given Sudoku board without modifying the input array.

- `board`: the 9x9 Sudoku board (`[row, col]`, `0` = empty). Must not be modified.
- **Returns:** a `SolveResult` where `Solved` indicates whether a solution was found and `Board` is never `null` (containing a solved copy of the board if solvable, or an unchanged copy of the input board if unsolvable, including when a well-formed board already violates Sudoku rules).

## Invalid input and error handling

All four `ISudokuEngine` methods validate their arguments as follows:

| Condition | Exception | `IsValidMove` | `GetConflicts` | `IsComplete` | `Solve` |
| --- | --- | --- | --- | --- | --- |
| `board` is `null` | `ArgumentNullException` | Throws | Throws | Throws | Throws |
| `board.GetLength(0) != 9` or `board.GetLength(1) != 9` | `ArgumentException` | Throws | Throws | Throws | Throws |
| Any cell in `board` is outside `0..9` | `ArgumentException` | Throws | Throws | Throws | Throws |
| `row` or `col` is outside `0..8` | `ArgumentOutOfRangeException` | Throws | N/A | N/A | N/A |
| `value` is outside `0..9` | `ArgumentOutOfRangeException` | Throws | N/A | N/A | N/A |

### Rule-violating boards are valid input

A well-formed 9x9 board whose cells are all in `0..9` is **valid input** even when it violates Sudoku rules (for example, containing duplicate digits in a row, column, or 3x3 box), and **never throws**:

- `IsValidMove` reports `false` when placing `value` (`1`–`9`) creates a duplicate (or `true` when `value` is `0` or creates no duplicate at that cell).
- `GetConflicts` returns the conflicting non-empty cells in the returned `CellPosition[]`.
- `IsComplete` returns `false`.
- `Solve` returns a `SolveResult` with `Solved = false` and `Board` holding an unchanged copy of the input `board`.

Therefore, a `false` return value from `IsValidMove` or `IsComplete` **only ever** means "violates Sudoku rules / not complete", and **never** means "bad input".
