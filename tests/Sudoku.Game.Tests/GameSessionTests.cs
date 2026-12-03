using System;
using System.Collections.Generic;
using Sudoku.Contracts;
using Sudoku.Imperative;
using Xunit;

namespace Sudoku.Game.Tests;

public class GameSessionTests
{
    public static IEnumerable<object[]> AllPuzzleIds()
    {
        foreach (PuzzleInfo puzzle in PuzzleBank.All)
        {
            yield return new object[] { puzzle.Id };
        }
    }

    [Fact]
    public void Constructor_And_EngineSetter_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => new GameSession(null!));

        GameSession session = new GameSession(new ImperativeEngine());
        Assert.Throws<ArgumentNullException>(() => session.Engine = null!);
    }

    [Fact]
    public void MembersRequiringActiveGame_ThrowInvalidOperationException_WhenNoGameActive()
    {
        GameSession session = new GameSession(new ImperativeEngine());

        Assert.False(session.HasGame);
        Assert.Null(session.CurrentPuzzle);
        Assert.Equal(0, session.HintsUsed);
        Assert.False(session.RejectConflictingMoves);

        Assert.Throws<ArgumentNullException>(() => session.StartNewGame(null!));
        Assert.Throws<InvalidOperationException>(() => session.GetCell(0, 0));
        Assert.Throws<InvalidOperationException>(() => session.IsGiven(0, 0));
        Assert.Throws<InvalidOperationException>(() => session.GetBoardSnapshot());
        Assert.Throws<InvalidOperationException>(() => session.TryPlace(0, 0, 1));
        Assert.Throws<InvalidOperationException>(() => session.GetConflicts());
        Assert.Throws<InvalidOperationException>(() => session.IsSolved());
        Assert.Throws<InvalidOperationException>(() => session.Reset());
        Assert.Throws<InvalidOperationException>(() => session.ApplyHint());
        Assert.Throws<InvalidOperationException>(() => session.ShowSolution());
    }

    [Fact]
    public void StartNewGame_LoadsGivensAndSnapshotReturnsIndependentCopy()
    {
        PuzzleInfo puzzle = PuzzleBank.FindById("medium-1")!;
        GameSession session = new GameSession(new ImperativeEngine());

        session.StartNewGame(puzzle);

        Assert.True(session.HasGame);
        Assert.Same(puzzle, session.CurrentPuzzle);
        Assert.Equal(0, session.HintsUsed);

        int[,] expected = puzzle.CreateBoard();
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                Assert.Equal(expected[r, c], session.GetCell(r, c));
                Assert.Equal(expected[r, c] != 0, session.IsGiven(r, c));
            }
        }

        int[,] snapshot1 = session.GetBoardSnapshot();
        int[,] snapshot2 = session.GetBoardSnapshot();
        Assert.NotSame(snapshot1, snapshot2);
        snapshot1[0, 2] = 9;
        Assert.Equal(0, snapshot2[0, 2]);
        Assert.Equal(0, session.GetCell(0, 2));
    }

    [Fact]
    public void GetCell_And_IsGiven_ValidateIndices()
    {
        GameSession session = new GameSession(new ImperativeEngine());
        session.StartNewGame(PuzzleBank.FindById("medium-1")!);

        Assert.Throws<ArgumentOutOfRangeException>(() => session.GetCell(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.GetCell(9, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.GetCell(0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.GetCell(0, 9));

        Assert.Throws<ArgumentOutOfRangeException>(() => session.IsGiven(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.IsGiven(9, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.IsGiven(0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.IsGiven(0, 9));
    }

    [Fact]
    public void TryPlace_HandlesPlacedClearedGivenViolationAndOutOfRange()
    {
        PuzzleInfo puzzle = PuzzleBank.FindById("medium-1")!;
        GameSession session = new GameSession(new ImperativeEngine());
        session.StartNewGame(puzzle);

        // Out-of-range arguments
        Assert.Throws<ArgumentOutOfRangeException>(() => session.TryPlace(-1, 2, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.TryPlace(9, 2, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.TryPlace(0, -1, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.TryPlace(0, 9, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.TryPlace(0, 2, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.TryPlace(0, 2, 10));

        // Given cell (0, 0) == 5 cannot be modified or cleared
        Assert.Equal(PlaceResult.RejectedGivenCell, session.TryPlace(0, 0, 4));
        Assert.Equal(PlaceResult.RejectedGivenCell, session.TryPlace(0, 0, 0));
        Assert.Equal(5, session.GetCell(0, 0));

        // Place valid digit in empty cell (0, 2), then clear with 0
        Assert.Equal(PlaceResult.Placed, session.TryPlace(0, 2, 4));
        Assert.Equal(4, session.GetCell(0, 2));
        Assert.Equal(PlaceResult.Cleared, session.TryPlace(0, 2, 0));
        Assert.Equal(0, session.GetCell(0, 2));

        // Conflicting move (5 at (0, 2) conflicts with given 5 at (0, 0)):
        // Allowed by default (RejectConflictingMoves == false), and reported by GetConflicts()
        Assert.False(session.RejectConflictingMoves);
        Assert.Equal(PlaceResult.Placed, session.TryPlace(0, 2, 5));
        Assert.Equal(5, session.GetCell(0, 2));

        CellPosition[] conflicts = session.GetConflicts();
        Assert.Equal(2, conflicts.Length);
        Assert.Contains(new CellPosition(0, 0), conflicts);
        Assert.Contains(new CellPosition(0, 2), conflicts);

        // Clear conflict and enable strict rejection
        Assert.Equal(PlaceResult.Cleared, session.TryPlace(0, 2, 0));
        session.RejectConflictingMoves = true;
        Assert.Equal(PlaceResult.RejectedRuleViolation, session.TryPlace(0, 2, 5));
        Assert.Equal(0, session.GetCell(0, 2));

        // Valid move still succeeds when RejectConflictingMoves is true
        Assert.Equal(PlaceResult.Placed, session.TryPlace(0, 2, 4));
        Assert.Equal(4, session.GetCell(0, 2));
    }

    [Fact]
    public void IsSolved_ReflectsStartShowSolutionAndManualCompletion()
    {
        PuzzleInfo puzzle = PuzzleBank.FindById("medium-1")!;
        GameSession session = new GameSession(new ImperativeEngine());
        session.StartNewGame(puzzle);

        Assert.False(session.IsSolved());

        // Solve manually using the independent test-side solver helper
        var (count, solution) = SudokuSolutionCounter.CountSolutionsUpToTwo(puzzle.CreateBoard());
        Assert.Equal(1, count);
        Assert.NotNull(solution);

        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (!session.IsGiven(r, c))
                {
                    Assert.Equal(PlaceResult.Placed, session.TryPlace(r, c, solution[r, c]));
                }
            }
        }

        Assert.True(session.IsSolved());

        // Reset then verify ShowSolution makes IsSolved true
        session.Reset();
        Assert.False(session.IsSolved());
        session.ShowSolution();
        Assert.True(session.IsSolved());
    }

    [Fact]
    public void Reset_RestoresGivensClearsUserEntriesAndHintsUsedAndKeepsGameActive()
    {
        PuzzleInfo puzzle = PuzzleBank.FindById("easy-1")!;
        GameSession session = new GameSession(new ImperativeEngine());
        session.StartNewGame(puzzle);

        Hint? hint = session.ApplyHint();
        Assert.NotNull(hint);
        Assert.Equal(1, session.HintsUsed);

        // Place another user entry on the next empty cell
        int extraRow = -1;
        int extraCol = -1;
        for (int r = 0; r < 9 && extraRow < 0; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (session.GetCell(r, c) == 0)
                {
                    extraRow = r;
                    extraCol = c;
                    break;
                }
            }
        }

        Assert.Equal(PlaceResult.Placed, session.TryPlace(extraRow, extraCol, 9));

        session.Reset();

        Assert.True(session.HasGame);
        Assert.Same(puzzle, session.CurrentPuzzle);
        Assert.Equal(0, session.HintsUsed);

        int[,] expected = puzzle.CreateBoard();
        AssertBoardsEqual(expected, session.GetBoardSnapshot());
    }

    [Fact]
    public void ApplyHint_And_ShowSolution_UseOriginalPuzzleSolutionEvenAfterWrongEntries()
    {
        PuzzleInfo puzzle = PuzzleBank.FindById("medium-1")!;
        var (_, uniqueSolution) = SudokuSolutionCounter.CountSolutionsUpToTwo(puzzle.CreateBoard());
        Assert.NotNull(uniqueSolution);

        GameSession session = new GameSession(new ImperativeEngine());
        session.StartNewGame(puzzle);

        // Find first two empty cells in row-major order: (0, 2) and (0, 3) for medium-1
        Assert.Equal(0, session.GetCell(0, 2));
        Assert.Equal(0, session.GetCell(0, 3));

        // Enter an intentionally wrong digit into the second empty cell (0, 3)
        int wrongDigit = uniqueSolution[0, 3] == 9 ? 1 : 9;
        Assert.Equal(PlaceResult.Placed, session.TryPlace(0, 3, wrongDigit));

        // First hint fills (0, 2) with the unique solution's digit
        Hint? firstHint = session.ApplyHint();
        Assert.NotNull(firstHint);
        Assert.Equal(new Hint(0, 2, uniqueSolution[0, 2]), firstHint.Value);
        Assert.Equal(uniqueSolution[0, 2], session.GetCell(0, 2));
        Assert.Equal(1, session.HintsUsed);

        // ShowSolution overwrites the wrong entry and yields the unique solution without changing HintsUsed
        session.ShowSolution();
        Assert.Equal(1, session.HintsUsed);
        Assert.True(session.IsSolved());
        AssertBoardsEqual(uniqueSolution, session.GetBoardSnapshot());

        // ApplyHint returns null when no empty cell remains
        Assert.Null(session.ApplyHint());
        Assert.Equal(1, session.HintsUsed);
    }

    [Fact]
    public void StubEngine_CachesSolutionAcrossHintsAndShowSolution_AndResetsCacheOnEngineSwap()
    {
        PuzzleInfo puzzle = PuzzleBank.FindById("easy-1")!;
        StubSudokuEngine stub1 = new StubSudokuEngine(new ImperativeEngine());
        GameSession session = new GameSession(stub1);
        session.StartNewGame(puzzle);

        Assert.Equal(0, stub1.SolveCallCount);

        Hint? h1 = session.ApplyHint();
        Hint? h2 = session.ApplyHint();
        Assert.NotNull(h1);
        Assert.NotNull(h2);
        Assert.Equal(1, stub1.SolveCallCount);

        session.ShowSolution();
        Assert.Equal(1, stub1.SolveCallCount);

        // Reset preserves cached solution, so applying hint again does not re-solve
        session.Reset();
        Hint? h3 = session.ApplyHint();
        Assert.NotNull(h3);
        Assert.Equal(1, stub1.SolveCallCount);

        // Swap engine mid-game: keeps current board, discards cached solution, calls new engine's Solve once
        int[,] boardBeforeSwap = session.GetBoardSnapshot();
        StubSudokuEngine stub2 = new StubSudokuEngine(new ImperativeEngine());
        session.Engine = stub2;

        AssertBoardsEqual(boardBeforeSwap, session.GetBoardSnapshot());
        Assert.Equal(0, stub2.SolveCallCount);

        Hint? h4 = session.ApplyHint();
        Assert.NotNull(h4);
        Assert.Equal(1, stub2.SolveCallCount);

        session.ShowSolution();
        Assert.Equal(1, stub2.SolveCallCount);
        Assert.Equal(1, stub1.SolveCallCount);
    }

    [Fact]
    public void StubEngine_ReturningUnsolved_CausesApplyHintAndShowSolutionToThrow()
    {
        PuzzleInfo puzzle = PuzzleBank.FindById("easy-1")!;
        StubSudokuEngine failingStub = new StubSudokuEngine(new ImperativeEngine())
        {
            ShouldSolve = false,
        };
        GameSession session = new GameSession(failingStub);
        session.StartNewGame(puzzle);

        InvalidOperationException hintEx = Assert.Throws<InvalidOperationException>(() => session.ApplyHint());
        Assert.Equal("The puzzle has no solution.", hintEx.Message);
        Assert.Equal(0, session.HintsUsed);

        InvalidOperationException showEx = Assert.Throws<InvalidOperationException>(() => session.ShowSolution());
        Assert.Equal("The puzzle has no solution.", showEx.Message);
    }

    [Fact]
    public void GameSession_AlwaysPassesDefensiveCopyToEngine()
    {
        PuzzleInfo puzzle = PuzzleBank.FindById("medium-1")!;
        StubSudokuEngine mutatingStub = new StubSudokuEngine(new ImperativeEngine())
        {
            MutateReceivedBoard = true,
        };

        GameSession session = new GameSession(mutatingStub)
        {
            RejectConflictingMoves = true,
        };
        session.StartNewGame(puzzle);

        int[,] expectedInitial = puzzle.CreateBoard();

        Assert.Equal(PlaceResult.Placed, session.TryPlace(0, 2, 4));
        expectedInitial[0, 2] = 4;

        _ = session.GetConflicts();
        _ = session.IsSolved();
        _ = session.ApplyHint();

        // Even though the stub wrote 9 into board[0, 0] whenever called, session's (0, 0) remains 5
        Assert.Equal(5, session.GetCell(0, 0));
        Assert.Equal(expectedInitial[0, 0], session.GetCell(0, 0));
    }

    [Theory]
    [MemberData(nameof(AllPuzzleIds))]
    public void AllBankPuzzles_StartShowSolutionAndIsSolved_Succeed(string puzzleId)
    {
        PuzzleInfo puzzle = PuzzleBank.FindById(puzzleId)!;
        GameSession session = new GameSession(new ImperativeEngine());

        session.StartNewGame(puzzle);
        Assert.True(session.HasGame);
        Assert.Empty(session.GetConflicts());
        Assert.False(session.IsSolved());

        session.ShowSolution();
        Assert.True(session.IsSolved());
        Assert.Empty(session.GetConflicts());
        Assert.Null(session.ApplyHint());
    }

    private static void AssertBoardsEqual(int[,] expected, int[,] actual)
    {
        Assert.Equal(9, actual.GetLength(0));
        Assert.Equal(9, actual.GetLength(1));

        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                Assert.Equal(expected[r, c], actual[r, c]);
            }
        }
    }
}
