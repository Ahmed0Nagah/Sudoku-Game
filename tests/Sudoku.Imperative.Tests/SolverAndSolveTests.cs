using System;
using System.Collections.Generic;
using Sudoku.Contracts;
using Xunit;

namespace Sudoku.Imperative.Tests;

public class SolverAndSolveTests
{
    private const string ClassicPuzzle =
        "53..7....6..195....98....6.8...6...34..8.3..17...2...6.6....28....419..5....8..79";

    private const string ExpectedClassicSolution =
        "534678912672195348198342567859761423426853791713924856961537284287419635345286179";

    private readonly ISudokuEngine _engine = new ImperativeEngine();

    [Fact]
    public void Solve_ClassicPuzzle_ReturnsExpectedSolutionAndPreservesInput()
    {
        int[,] board = BoardUtil.ParseBoard(ClassicPuzzle);
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);
        int[,] expected = BoardUtil.ParseBoard(ExpectedClassicSolution);

        SolveResult result = _engine.Solve(board);

        Assert.True(result.Solved);
        Assert.NotNull(result.Board);
        Assert.NotSame(board, result.Board);
        Assert.True(SudokuTestOracle.IsComplete(result.Board));
        Assert.Empty(SudokuTestOracle.GetConflicts(result.Board));
        AssertGivensPreserved(snapshot, result.Board);
        AssertBoardsEqual(expected, result.Board);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void Solve_AlreadySolvedBoard_ReturnsSolvedCopyWithoutModifyingInput()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        SolveResult result = _engine.Solve(board);

        Assert.True(result.Solved);
        Assert.NotSame(board, result.Board);
        AssertBoardsEqual(snapshot, result.Board);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void Solve_EmptyBoard_ReturnsValidSolutionWithAscendingFirstRow()
    {
        int[,] board = new int[9, 9];
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        SolveResult result = _engine.Solve(board);

        Assert.True(result.Solved);
        Assert.NotSame(board, result.Board);
        Assert.True(SudokuTestOracle.IsComplete(result.Board));
        Assert.Empty(SudokuTestOracle.GetConflicts(result.Board));

        for (int col = 0; col < 9; col++)
        {
            Assert.Equal(col + 1, result.Board[0, col]);
        }

        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void Solve_BoardWithDuplicateDigitsInRow_ReturnsUnsolvedCopyWithoutException()
    {
        int[,] board = new int[9, 9];
        board[0, 0] = 5;
        board[0, 4] = 5;
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        SolveResult result = _engine.Solve(board);

        Assert.False(result.Solved);
        Assert.NotSame(board, result.Board);
        AssertBoardsEqual(snapshot, result.Board);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void Solve_ConsistentButUnsolvableBoard_ReturnsUnsolvedUnchangedCopy()
    {
        int[,] board = new int[9, 9];
        for (int col = 0; col < 8; col++)
        {
            board[0, col] = col + 1;
        }
        board[1, 8] = 9; // Blocks 9 from (0, 8), making row 0 uncompletable
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        Assert.Empty(_engine.GetConflicts(board));

        SolveResult result = _engine.Solve(board);

        Assert.False(result.Solved);
        Assert.NotSame(board, result.Board);
        AssertBoardsEqual(snapshot, result.Board);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void Solve_InvalidInputs_ThrowContractExceptionsAndLeaveInputUnchanged()
    {
        Assert.Throws<ArgumentNullException>(() => _engine.Solve(null!));
        Assert.Throws<ArgumentException>(() => _engine.Solve(new int[8, 9]));

        int[,] invalidCellBoard = SudokuTestOracle.CreateSolvedFixture();
        invalidCellBoard[4, 4] = 10;
        int[,] snapshot = SudokuTestOracle.CloneBoard(invalidCellBoard);

        Assert.Throws<ArgumentException>(() => _engine.Solve(invalidCellBoard));
        AssertBoardsEqual(snapshot, invalidCellBoard);
    }

    [Fact]
    public void TrySolveInPlace_UnsolvableBoard_ReturnsFalseAndRestoresExactEntryState()
    {
        int[,] board = new int[9, 9];
        for (int col = 0; col < 8; col++)
        {
            board[0, col] = col + 1;
        }
        board[1, 8] = 9;
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool solved = Solver.TrySolveInPlace(board);

        Assert.False(solved);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void TrySolveInPlace_ClassicPuzzle_ReturnsTrueWithNoZeros()
    {
        int[,] board = BoardUtil.ParseBoard(ClassicPuzzle);

        bool solved = Solver.TrySolveInPlace(board);

        Assert.True(solved);
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                Assert.NotEqual(0, board[row, col]);
            }
        }
        Assert.True(SudokuTestOracle.IsComplete(board));
    }

    [Fact]
    public void Solve_Randomized100PuzzlesWith30To50Blanks_SolvesAllAndPreservesGivens()
    {
        Random rng = new Random(777);

        for (int trial = 0; trial < 100; trial++)
        {
            int[,] board = SudokuTestOracle.CreateSolvedFixture();
            int blankCount = rng.Next(30, 51);

            int[] cellIndices = new int[81];
            for (int i = 0; i < 81; i++)
            {
                cellIndices[i] = i;
            }

            for (int i = 0; i < blankCount; i++)
            {
                int swapIndex = rng.Next(i, 81);
                (cellIndices[i], cellIndices[swapIndex]) = (cellIndices[swapIndex], cellIndices[i]);
                int cell = cellIndices[i];
                board[cell / 9, cell % 9] = 0;
            }

            int[,] snapshot = SudokuTestOracle.CloneBoard(board);

            SolveResult result = _engine.Solve(board);

            Assert.True(result.Solved);
            Assert.NotSame(board, result.Board);
            Assert.True(SudokuTestOracle.IsComplete(result.Board));
            Assert.Empty(SudokuTestOracle.GetConflicts(result.Board));
            AssertGivensPreserved(snapshot, result.Board);
            AssertBoardsEqual(snapshot, board);
        }
    }

    private static void AssertGivensPreserved(int[,] expectedInput, int[,] solvedBoard)
    {
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (expectedInput[r, c] != 0)
                {
                    Assert.Equal(expectedInput[r, c], solvedBoard[r, c]);
                }
            }
        }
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
