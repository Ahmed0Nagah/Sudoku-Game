# Sudoku — Functional (F#) vs. Imperative (C#)

A Concepts of Programming Languages university project implementing the same Sudoku solver and playable desktop GUI twice under a single shared .NET contract:

1. **Imperative C#** (`Sudoku.Imperative`) — implemented by `Nagah`
2. **Functional F#** (`Sudoku.Functional`) — implemented by `Gamal`

Both engines implement the shared `ISudokuEngine` interface in `Sudoku.Contracts` so the shared C# GUI (implemented by `Nagah`) can run against either paradigm interchangeably.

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
│   ├── IMPERATIVE_RULES.md             # Paradigm rules for Sudoku.Imperative
│   └── PERFORMANCE_NOTES.md            # Imperative solver timings & design notes
├── src/
│   ├── Sudoku.Contracts/               # Shared C# contract (ISudokuEngine, CellPosition, SolveResult)
│   ├── Sudoku.Game/                    # Shared puzzle bank & metadata (references Sudoku.Contracts only)
│   ├── Sudoku.Imperative/              # Imperative C# engine (ImperativeEngine : ISudokuEngine)
│   └── Sudoku.Functional/              # (To be added) Functional F# engine implementing ISudokuEngine
└── tests/
    ├── Sudoku.Imperative.Tests/        # xUnit tests for Sudoku.Imperative
    └── Sudoku.Game.Tests/              # xUnit tests for Sudoku.Game & puzzle bank uniqueness
```

## Folder Ownership

| Path | Owner | Notes |
| --- | --- | --- |
| `src/Sudoku.Contracts/` | Shared (`Nagah` & `Gamal`) | Changes require agreement and approval from both owners |
| `src/Sudoku.Game/` | `Nagah` | Imperative/UI owner; depends only on `Sudoku.Contracts` |
| `src/Sudoku.Imperative/` | `Nagah` | Must follow `docs/IMPERATIVE_RULES.md` |
| `src/Sudoku.Functional/` | `Gamal` | Functional F# implementation of `ISudokuEngine` |
| `tests/Sudoku.Imperative.Tests/` | `Nagah` | Unit tests for the imperative engine |
| `tests/Sudoku.Game.Tests/` | `Nagah` | Unit tests for `Sudoku.Game` puzzle bank |
| UI project (upcoming C# GUI) | `Nagah` | Consumes `ISudokuEngine` from `Sudoku.Contracts` |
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

# Run tests (once test projects are added)
dotnet test
```

## Adding `src/Sudoku.Functional` (`Gamal`)

To create the F# functional engine project, reference `Sudoku.Contracts`, and register it in `Sudoku.sln`, run from the repository root:

```bash
dotnet new classlib -lang F# -n Sudoku.Functional -o src/Sudoku.Functional -f net10.0
dotnet add src/Sudoku.Functional/Sudoku.Functional.fsproj reference src/Sudoku.Contracts/Sudoku.Contracts.csproj
dotnet sln Sudoku.sln add src/Sudoku.Functional/Sudoku.Functional.fsproj
```

Then implement `Sudoku.Contracts.ISudokuEngine` in `Sudoku.Functional` following the exact semantics and input-immutability guarantee documented in `docs/CONTRACT.md`, and verify the solution builds cleanly with `dotnet build`.
