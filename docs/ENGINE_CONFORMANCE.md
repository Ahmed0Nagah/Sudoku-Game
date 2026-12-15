# Engine Conformance Suite (`Sudoku.EngineConformance.Tests`)

Provides a paradigm-neutral correctness suite for every registered `ISudokuEngine` implementation (`Imperative` and `Functional`) strictly through the public `ISudokuEngine` contract in `docs/CONTRACT.md`.

## Coverage

- **`IsValidMove`**: valid placements, row/column/box conflicts, ignoring the cell's current content, `0` always valid, and input immutability.
- **`GetConflicts`**: solved/empty boards, row/box/multi-unit duplicates appearing once in strict row-major order, and input immutability.
- **`IsComplete`**: solved grids, missing cells, row swaps breaking columns/boxes, empty boards, and input immutability.
- **`Solve`**: classic puzzle, already-solved boards, empty boards, duplicate-digit and consistent unsolvable boards, repeated calls, and input immutability.
- **Contract Exceptions**: `ArgumentNullException`, `ArgumentException`, and `ArgumentOutOfRangeException` on invalid inputs.
- **300-Board Randomized Oracle Cross-Check**: compares `GetConflicts`, `IsComplete`, and `IsValidMove` against an independent oracle (seed `12345`).
- **All 15 `PuzzleBank` Puzzles**: verifies conflict-free start, unique solution match, preserved givens, and `IsComplete == true`.
- **Cross-Engine Pairwise Agreement**: verifies `Imperative` and `Functional` agree on all 15 bank puzzles and 300 randomized boards.
