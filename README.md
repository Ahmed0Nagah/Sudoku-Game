# Sudoku — Imperative vs. Pure Functional C#

A university project for the **Concepts of Programming Languages** course comparing the **Imperative** and **Pure Functional** programming paradigms in **C# (.NET 10)** through a 9x9 Sudoku solver and playable desktop application. Both engines implement a single shared contract so the game logic and WinForms GUI can run against either paradigm interchangeably.

## Architecture & Project Structure

```text
.
├── Sudoku.sln
├── global.json
├── docs/
│   ├── CONTRACT.md
│   ├── ENGINE_CONFORMANCE.md
│   ├── GAME_SESSION.md
│   ├── GUI_MANUAL_TEST.md
│   ├── IMPERATIVE_RULES.md
│   └── PERFORMANCE_NOTES.md
└── src/
    ├── Sudoku.Contracts/    # Shared ISudokuEngine interface, CellPosition, and SolveResult enforcing input immutability across both paradigms.
    ├── Sudoku.Imperative/   # Imperative implementation using mutable 2D arrays, explicit for/while loops, and iterative in-place backtracking (no LINQ, no recursion).
    ├── Sudoku.Functional/   # Pure functional implementation using ImmutableArray<int>, record types, LINQ expressions, pattern matching, and recursive backtracking with MRV (Minimum Remaining Values).
    ├── Sudoku.Game/         # Shared game session state (GameSession), move validation modes, hint/solution caching, and a 15-puzzle bank (Easy, Medium, Hard).
    └── Sudoku.UI/           # Shared WinForms desktop GUI that allows playing Sudoku and switching between the Imperative and Functional engines at runtime.
```

- `src/Sudoku.Contracts`: Shared `ISudokuEngine` interface, `CellPosition`, and `SolveResult` enforcing input immutability across both paradigms.
- `src/Sudoku.Imperative`: Imperative implementation using mutable 2D arrays, explicit `for`/`while` loops, and iterative in-place backtracking (no LINQ, no recursion).
- `src/Sudoku.Functional`: Pure functional implementation using `ImmutableArray<int>`, `record` types, LINQ expressions, pattern matching, and recursive backtracking with MRV (Minimum Remaining Values).
- `src/Sudoku.Game`: Shared game session state (`GameSession`), move validation modes, hint/solution caching, and a 15-puzzle bank (`Easy`, `Medium`, `Hard`).
- `src/Sudoku.UI`: Shared WinForms desktop GUI that allows playing Sudoku and switching between the `Imperative` and `Functional` engines at runtime.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`net10.0` for libraries and `net10.0-windows` on Windows for the WinForms desktop GUI; SDK `10.0.202` configured in `global.json`).

## How to Build & Run

Run commands from the repository root:

```bash
# Build the entire solution
dotnet build

# Run the WinForms GUI application
dotnet run --project src/Sudoku.UI
```

## How to Use the GUI

1. **Select Engine:** Use the **Engine** dropdown to switch between `Imperative` and `Functional` at runtime while preserving the current board.
2. **Choose Puzzle:** Select a **Difficulty** (`Easy`, `Medium`, or `Hard`) and a **Puzzle** ID, then click **New Game** to start.
3. **Enter & Clear Digits:** Click any cell or move with the arrow keys, then enter `1`–`9` (keyboard, NumPad, or on-screen digit buttons) to place a digit, or press `0` / `Delete` / `Backspace` (or click **Erase**) to clear a cell. Fixed puzzle givens cannot be edited.
4. **Actions & Validation Modes:**
   - **Hint:** Fills the first empty cell in row-major order using the active engine's solution of the original puzzle.
   - **Solve:** Solves and displays the complete solution using the active engine.
   - **Reset:** Restores the board to the current puzzle's original givens after confirmation.
   - **Reject conflicting moves:** When unchecked (default), conflicting entries are allowed and highlighted in red; when checked, moves that violate row, column, or 3x3 box rules are blocked immediately.
