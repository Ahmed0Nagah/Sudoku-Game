# Shared Game Session (`Sudoku.Game`)

`GameSession` manages the active Sudoku board, fixed given cells, move placement rules, hints, reset, and solution display on top of `ISudokuEngine` and `PuzzleBank`. It lets the shared UI work identically with either engine implementation (`ImperativeEngine` or the F# functional engine).

## Public API

| Type / Member | Kind | Summary |
| --- | --- | --- |
| `PlaceResult` | `enum` | `Placed`, `Cleared`, `RejectedGivenCell`, `RejectedRuleViolation` |
| `Hint(int Row, int Col, int Value)` | `readonly record struct` | Coordinate and digit applied by `ApplyHint()` |
| `GameSession(ISudokuEngine engine)` | Constructor | Initializes session; throws `ArgumentNullException` if `engine` is `null` |
| `Engine` | `ISudokuEngine` (`get`/`set`) | Active engine; setter rejects `null` and clears the cached solution |
| `RejectConflictingMoves` | `bool` (`get`/`set`) | Controls whether conflicting moves are rejected (default `false`) |
| `HasGame` | `bool` (`get`) | `true` once `StartNewGame` has been called |
| `CurrentPuzzle` | `PuzzleInfo?` (`get`) | Active puzzle metadata, or `null` before a game starts |
| `HintsUsed` | `int` (`get`) | Number of hints applied in the current game |
| `StartNewGame(PuzzleInfo puzzle)` | Method | Loads puzzle, marks givens, resets `HintsUsed` and solution cache |
| `GetCell(int row, int col)` | Method | Reads cell value (`0..9`); checks active game and `0..8` bounds |
| `IsGiven(int row, int col)` | Method | Checks if a cell is a fixed given; checks active game and `0..8` bounds |
| `GetBoardSnapshot()` | Method | Returns a fresh 9x9 `int[,]` copy of the current board |
| `TryPlace(int row, int col, int value)` | Method | Places `1..9` or clears with `0`; protects givens and optionally rejects conflicts |
| `GetConflicts()` | Method | Delegates to `Engine.GetConflicts` using a defensive copy of the board |
| `IsSolved()` | Method | Delegates to `Engine.IsComplete` using a defensive copy of the board |
| `Reset()` | Method | Restores original givens and sets `HintsUsed` to `0` (keeps cached solution) |
| `ApplyHint()` | Method | Fills the first empty cell (row-major) from the cached original solution (`null` if full) |
| `ShowSolution()` | Method | Fills all non-given cells from the cached original solution without changing `HintsUsed` |

## Design Decisions

1. **Conflicting moves are allowed by default (`RejectConflictingMoves = false`)**: players can freely enter mistakes like on paper, and the UI can highlight all conflicts via `GetConflicts()`. Enabling `RejectConflictingMoves` switches `TryPlace` into strict mode (`RejectedRuleViolation`).
2. **Hints and `ShowSolution` come from the original puzzle's givens**: the session lazily solves `CurrentPuzzle.CreateBoard()` once and caches the result, rather than solving the user's modified board. That guarantees hints and `ShowSolution` remain accurate even after wrong user entries elsewhere, and throw `InvalidOperationException("The puzzle has no solution.")` if the engine reports `Solved = false`.
3. **The engine is swappable at runtime**: assigning `session.Engine` switches the active `ISudokuEngine` mid-game while preserving the player's current board and `HintsUsed`, invalidating only the cached solution so subsequent hints or `ShowSolution` invoke the new engine.
