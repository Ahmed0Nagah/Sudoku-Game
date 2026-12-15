# Shared Contract (`Sudoku.Contracts`)

Defines the shared types in `src/Sudoku.Contracts/` used by `Sudoku.Imperative`, `Sudoku.Functional`, `Sudoku.Game`, and `Sudoku.UI`.

## Board Representation

- **Type:** `int[,]` (9x9 two-dimensional array)
- **Indexing:** `[row, col]` with zero-based indices `0..8`
- **Values:** `0` = empty, `1`–`9` = placed digits

## Input Immutability

No method on `ISudokuEngine` may modify its input `board` array. Operations that need working state must allocate a copy and leave the caller's array unchanged.

## Types

### `CellPosition`

```csharp
public readonly record struct CellPosition(int Row, int Col);
```

### `SolveResult`

- `bool Solved { get; }` — `true` if a valid solution was found.
- `int[,] Board { get; }` — never `null`; contains a solved copy when `Solved` is `true`, or an unchanged copy of the input board when `false`.
- `SolveResult(bool solved, int[,] board)` — throws `ArgumentNullException` if `board` is `null`.

### `ISudokuEngine`

- `bool IsValidMove(int[,] board, int row, int col, int value)`
  - Returns `true` if `value == 0`, or if placing `value` (`1`–`9`) at `(row, col)` creates no duplicate in its row, column, or 3x3 box while ignoring the cell's current content; otherwise `false`.
- `CellPosition[] GetConflicts(int[,] board)`
  - Returns all non-empty cells participating in a duplicate in any row, column, or 3x3 box (once each, in strict row-major order).
- `bool IsComplete(int[,] board)`
  - Returns `true` if every cell is `1`–`9` with no duplicates; otherwise `false`.
- `SolveResult Solve(int[,] board)`
  - Returns a solved copy (`Solved = true`), or an unchanged copy (`Solved = false`) if unsolvable (including boards that already contain duplicates).

## Error Handling

| Condition | Exception | `IsValidMove` | `GetConflicts` | `IsComplete` | `Solve` |
| --- | --- | --- | --- | --- | --- |
| `board` is `null` | `ArgumentNullException` | Throws | Throws | Throws | Throws |
| `board` is not 9x9 | `ArgumentException` | Throws | Throws | Throws | Throws |
| Any cell is outside `0..9` | `ArgumentException` | Throws | Throws | Throws | Throws |
| `row` or `col` is outside `0..8` | `ArgumentOutOfRangeException` | Throws | N/A | N/A | N/A |
| `value` is outside `0..9` | `ArgumentOutOfRangeException` | Throws | N/A | N/A | N/A |

Well-formed 9x9 boards with values in `0..9` are valid input even if they violate Sudoku rules and must never throw.
