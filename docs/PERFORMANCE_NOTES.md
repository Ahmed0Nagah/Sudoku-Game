# Solver Performance Notes

## Algorithm

The `Sudoku.Imperative` solver (`Solver.TrySolveInPlace`) is a plain iterative backtracking algorithm:

- Empty cells are collected once in row-major order (`row` 0..8, `col` 0..8).
- For each empty cell, candidate digits are tried in ascending order from `1` to `9` without constraint propagation or variable-ordering heuristics.

## Measured Timings (Debug Configuration)

Measured in Debug mode with `Stopwatch` after JIT warmup:

| Puzzle | Givens | Solve Time (ms) |
| --- | --- | --- |
| Classic (`medium-1`) | 30 | 1.36 ms |
| AI Escargot (`hard-1`) | 23 | 2.94 ms |
| 17-given brute-force adversarial puzzle (`..............3.85..1.2.......5.7.....4...1...9.......5......73..2.1........4...9`) | 17 | 22,894 ms |

## UI & Puzzle Bank Implications

- A worst-case puzzle constructed to defeat row-major brute-force search (like the 17-given example above, at ~22.9 seconds) can make UI actions such as **Solve** or **Hint** appear to hang if executed synchronously on an unguided solver.
- The built-in `Sudoku.Game` puzzle bank (`PuzzleBank`) intentionally excludes any such adversarial puzzle; every built-in puzzle solves in a few milliseconds under the imperative engine.

## Design Choice (No MRV / Bitmasks)

A Minimum Remaining Values (MRV) heuristic combined with candidate bitmasks would solve even adversarial 17-given puzzles in milliseconds. It was considered and **deliberately not implemented** because this is an academic Concepts of Programming Languages project whose goal is to keep the imperative C# engine straightforward, clear, and focused on demonstrating imperative programming constructs rather than solver optimization.
