# Sudoku — Functional (F#) vs. Imperative (C#)

**Project goal:** implement the same Sudoku solver and playable game twice—Functional F# vs. Imperative C#—to compare the two programming paradigms under a shared contract and GUI.

1. **Imperative C#** (`Sudoku.Imperative`) — implemented by `Nagah`
2. **Functional F#** (`Sudoku.Functional`) — implemented by `Gamal`

Both engines implement the shared `ISudokuEngine` interface in `Sudoku.Contracts` so the shared C# GUI can run against either paradigm interchangeably.

## Repository Structure

```text
.
├── Sudoku.sln                          # Solution file
├── global.json                         # Pins .NET SDK 10.0.202 (rollForward: latestFeature)
├── README.md
├── CONTRIBUTING.md
├── .gitignore
├── .gitattributes
├── docs/
│   ├── CONTRACT.md                     # Shared contract specification & rules
│   ├── ENGINE_CONFORMANCE.md           # Shared engine conformance suite guide
│   ├── GAME_SESSION.md                 # GameSession API & design decisions
│   ├── IMPERATIVE_RULES.md             # Paradigm rules for Sudoku.Imperative
│   └── PERFORMANCE_NOTES.md            # Imperative solver timings & design notes
├── src/
│   ├── Sudoku.Contracts/               # Shared C# contract (ISudokuEngine, CellPosition, SolveResult)
│   ├── Sudoku.Game/                    # Game session, puzzle bank & metadata (references Sudoku.Contracts only)
│   ├── Sudoku.Imperative/              # Imperative C# engine (ImperativeEngine : ISudokuEngine)
│   ├── Sudoku.Functional/              # (To be added) Functional F# engine implementing ISudokuEngine
│   └── Sudoku.UI/                      # Playable C# WinForms GUI
└── tests/
    ├── Sudoku.EngineConformance.Tests/ # Shared engine conformance & cross-engine tests
    ├── Sudoku.Imperative.Tests/        # xUnit tests for Sudoku.Imperative
    └── Sudoku.Game.Tests/              # xUnit tests for Sudoku.Game (PuzzleBank & GameSession)
```

- `src/Sudoku.UI`: shared GUI; works with any registered `ISudokuEngine`; no Sudoku logic inside (supports mouse selection, on-screen buttons, and keyboard controls `1`–`9`, `0`/`Delete`/`Backspace`, and arrow keys).

## Folder Ownership

Each person edits only their own folders; changes to shared folders (`src/Sudoku.Contracts/` and `tests/Sudoku.EngineConformance.Tests/`) require approval from both owners.

| Path | Owner | Notes |
| --- | --- | --- |
| `src/Sudoku.Contracts/` | Shared (`Nagah` & `Gamal`) | Changes require approval from both owners |
| `tests/Sudoku.EngineConformance.Tests/` | Shared (`Nagah` & `Gamal`) | Changes require approval from both owners |
| `src/Sudoku.Imperative/` | `Nagah` | Must follow `docs/IMPERATIVE_RULES.md` |
| `src/Sudoku.Game/` | `Nagah` | Depends only on `Sudoku.Contracts` |
| `src/Sudoku.UI/` | `Nagah` | Playable C# WinForms GUI |
| `tests/Sudoku.Imperative.Tests/` | `Nagah` | Unit tests for `Sudoku.Imperative` |
| `tests/Sudoku.Game.Tests/` | `Nagah` | Unit tests for `Sudoku.Game` |
| `src/Sudoku.Functional/` (and its tests) | `Gamal` | Functional F# implementation of `ISudokuEngine` |
| `docs/` & root config files | Shared (`Nagah` & `Gamal`) | `docs/IMPERATIVE_RULES.md` applies to `Sudoku.Imperative` |

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) (`10.0.202` or a compatible `latestFeature` release as configured in `global.json`)

Verify your active SDK version from the repository root:

```bash
dotnet --version
```

## Build & Test Commands

Run all commands from the repository root:

```bash
# Restore dependencies
dotnet restore

# Build the entire solution
dotnet build

# Run tests
dotnet test

# Run the GUI
dotnet run --project src/Sudoku.UI
```

## Adding `src/Sudoku.Functional` (`Gamal`)

To create the F# functional engine project, reference `Sudoku.Contracts`, and register it in `Sudoku.sln`, run from the repository root:

```bash
dotnet new classlib -lang F# -n Sudoku.Functional -o src/Sudoku.Functional -f net10.0
dotnet add src/Sudoku.Functional/Sudoku.Functional.fsproj reference src/Sudoku.Contracts/Sudoku.Contracts.csproj
dotnet sln Sudoku.sln add src/Sudoku.Functional/Sudoku.Functional.fsproj
```

Then implement `Sudoku.Contracts.ISudokuEngine` in `Sudoku.Functional` following the exact semantics and input-immutability guarantee documented in `docs/CONTRACT.md`, and verify the solution builds cleanly with `dotnet build`.
