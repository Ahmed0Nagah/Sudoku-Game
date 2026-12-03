using System;
using System.Collections.Generic;
using System.Linq;
using Sudoku.Contracts;
using Xunit;

namespace Sudoku.Imperative.Tests;

public class RuleCheckerAndEngineTests
{
    private readonly ISudokuEngine _engine = new ImperativeEngine();

    [Fact]
    public void Fixture_SolvedGrid_IsValidAndCompleteAccordingToOracle()
    {
        int[,] solved = SudokuTestOracle.CreateSolvedFixture();

        Assert.True(SudokuTestOracle.IsComplete(solved));
        Assert.Empty(SudokuTestOracle.GetConflicts(solved));
    }

    [Fact]
    public void IsValidMove_ValidDigitInEmptyCell_ReturnsTrueAndLeavesBoardUnchanged()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        int missingValue = board[4, 4];
        board[4, 4] = 0;
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool valid = _engine.IsValidMove(board, 4, 4, missingValue);

        Assert.True(valid);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsValidMove_RowConflict_ReturnsFalseAndLeavesBoardUnchanged()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        board[0, 0] = 0;
        int rowDuplicate = board[0, 8]; // Same row, different box and column
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool valid = _engine.IsValidMove(board, 0, 0, rowDuplicate);

        Assert.False(valid);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsValidMove_ColumnConflict_ReturnsFalseAndLeavesBoardUnchanged()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        board[0, 0] = 0;
        int colDuplicate = board[8, 0]; // Same column, different box and row
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool valid = _engine.IsValidMove(board, 0, 0, colDuplicate);

        Assert.False(valid);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsValidMove_BoxOnlyConflict_ReturnsFalseAndLeavesBoardUnchanged()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        board[0, 0] = 0;
        int boxOnlyDuplicate = board[1, 1]; // Same top-left 3x3 box, different row and column
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool valid = _engine.IsValidMove(board, 0, 0, boxOnlyDuplicate);

        Assert.False(valid);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsValidMove_PlacingCellsOwnCurrentDigit_ReturnsTrue()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        int currentDigit = board[2, 5];
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool valid = _engine.IsValidMove(board, 2, 5, currentDigit);

        Assert.True(valid);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsValidMove_ValueZero_IsAlwaysTrueEvenWhenBoardHasConflicts()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        board[0, 1] = board[0, 0]; // Introduce a conflict on row 0 and box 0
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        Assert.True(_engine.IsValidMove(board, 0, 1, 0));
        Assert.True(_engine.IsValidMove(board, 4, 4, 0));
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsValidMove_InvalidBoardOrArguments_ThrowsContractExceptions()
    {
        int[,] validBoard = SudokuTestOracle.CreateSolvedFixture();
        int[,] snapshot = SudokuTestOracle.CloneBoard(validBoard);

        Assert.Throws<ArgumentNullException>(() => _engine.IsValidMove(null!, 0, 0, 1));
        Assert.Throws<ArgumentException>(() => _engine.IsValidMove(new int[8, 9], 0, 0, 1));
        Assert.Throws<ArgumentException>(() => _engine.IsValidMove(new int[9, 8], 0, 0, 1));

        int[,] negativeCellBoard = SudokuTestOracle.CloneBoard(validBoard);
        negativeCellBoard[0, 0] = -1;
        Assert.Throws<ArgumentException>(() => _engine.IsValidMove(negativeCellBoard, 1, 1, 1));

        int[,] tooLargeCellBoard = SudokuTestOracle.CloneBoard(validBoard);
        tooLargeCellBoard[8, 8] = 10;
        Assert.Throws<ArgumentException>(() => _engine.IsValidMove(tooLargeCellBoard, 1, 1, 1));

        Assert.Throws<ArgumentOutOfRangeException>(() => _engine.IsValidMove(validBoard, -1, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _engine.IsValidMove(validBoard, 9, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _engine.IsValidMove(validBoard, 0, -1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _engine.IsValidMove(validBoard, 0, 9, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _engine.IsValidMove(validBoard, 0, 0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _engine.IsValidMove(validBoard, 0, 0, 10));

        AssertBoardsEqual(snapshot, validBoard);
    }

    [Fact]
    public void GetConflicts_SolvedGrid_ReturnsEmptyAndLeavesBoardUnchanged()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        CellPosition[] conflicts = _engine.GetConflicts(board);

        Assert.Empty(conflicts);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void GetConflicts_EmptyBoard_ReturnsEmptyAndLeavesBoardUnchanged()
    {
        int[,] board = new int[9, 9];
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        CellPosition[] conflicts = _engine.GetConflicts(board);

        Assert.Empty(conflicts);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void GetConflicts_TwoEqualDigitsInRow_ReturnsExactTwoCells()
    {
        int[,] board = new int[9, 9];
        board[3, 1] = 7;
        board[3, 8] = 7; // Same row, different boxes
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        CellPosition[] conflicts = _engine.GetConflicts(board);

        Assert.Equal(
            new[] { new CellPosition(3, 1), new CellPosition(3, 8) },
            conflicts);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void GetConflicts_BoxOnlyConflict_ReturnsExactTwoCells()
    {
        int[,] board = new int[9, 9];
        board[6, 6] = 4;
        board[8, 7] = 4; // Same bottom-right 3x3 box, different row and column
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        CellPosition[] conflicts = _engine.GetConflicts(board);

        Assert.Equal(
            new[] { new CellPosition(6, 6), new CellPosition(8, 7) },
            conflicts);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void GetConflicts_CellConflictingInMultipleUnits_AppearsOnceAndRowMajor()
    {
        int[,] board = new int[9, 9];
        board[0, 0] = 9; // Conflicts with (0, 5) in row, (5, 0) in col, and (2, 2) in box
        board[0, 5] = 9;
        board[2, 2] = 9;
        board[5, 0] = 9;
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        CellPosition[] conflicts = _engine.GetConflicts(board);

        CellPosition[] expected =
        {
            new CellPosition(0, 0),
            new CellPosition(0, 5),
            new CellPosition(2, 2),
            new CellPosition(5, 0),
        };

        Assert.Equal(expected, conflicts);
        Assert.Equal(conflicts.Length, conflicts.Distinct().Count());
        AssertRowMajorOrder(conflicts);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void GetConflicts_InvalidBoard_ThrowsContractExceptions()
    {
        int[,] badCellBoard = new int[9, 9];
        badCellBoard[4, 4] = 10;

        int[,] negativeCellBoard = new int[9, 9];
        negativeCellBoard[1, 2] = -1;

        Assert.Throws<ArgumentNullException>(() => _engine.GetConflicts(null!));
        Assert.Throws<ArgumentException>(() => _engine.GetConflicts(new int[8, 9]));
        Assert.Throws<ArgumentException>(() => _engine.GetConflicts(new int[9, 8]));
        Assert.Throws<ArgumentException>(() => _engine.GetConflicts(badCellBoard));
        Assert.Throws<ArgumentException>(() => _engine.GetConflicts(negativeCellBoard));
    }

    [Fact]
    public void IsComplete_SolvedGrid_ReturnsTrueAndLeavesBoardUnchanged()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool complete = _engine.IsComplete(board);

        Assert.True(complete);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsComplete_OneCellEmptied_ReturnsFalseAndLeavesBoardUnchanged()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        board[8, 8] = 0;
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool complete = _engine.IsComplete(board);

        Assert.False(complete);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsComplete_SolvedGridWithTwoCellsSwappedInRow_ReturnsFalse()
    {
        int[,] board = SudokuTestOracle.CreateSolvedFixture();
        (board[0, 0], board[0, 1]) = (board[0, 1], board[0, 0]); // Rows stay valid, cols/box break
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool complete = _engine.IsComplete(board);

        Assert.False(complete);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsComplete_EmptyBoard_ReturnsFalse()
    {
        int[,] board = new int[9, 9];
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        bool complete = _engine.IsComplete(board);

        Assert.False(complete);
        AssertBoardsEqual(snapshot, board);
    }

    [Fact]
    public void IsComplete_InvalidBoard_ThrowsContractExceptions()
    {
        int[,] badCellBoard = new int[9, 9];
        badCellBoard[0, 0] = 10;

        int[,] negativeCellBoard = new int[9, 9];
        negativeCellBoard[0, 0] = -1;

        Assert.Throws<ArgumentNullException>(() => _engine.IsComplete(null!));
        Assert.Throws<ArgumentException>(() => _engine.IsComplete(new int[8, 9]));
        Assert.Throws<ArgumentException>(() => _engine.IsComplete(new int[9, 8]));
        Assert.Throws<ArgumentException>(() => _engine.IsComplete(badCellBoard));
        Assert.Throws<ArgumentException>(() => _engine.IsComplete(negativeCellBoard));
    }

    [Fact]
    public void RandomizedCrossCheck_300Boards_MatchesIndependentOracle()
    {
        Random rng = new Random(12345);

        for (int trial = 0; trial < 300; trial++)
        {
            int[,] board = SudokuTestOracle.CreateSolvedFixture();
            int overwriteCount = rng.Next(1, 7);

            for (int k = 0; k < overwriteCount; k++)
            {
                int r = rng.Next(0, 9);
                int c = rng.Next(0, 9);
                int v = rng.Next(0, 10);
                board[r, c] = v;
            }

            int[,] snapshot = SudokuTestOracle.CloneBoard(board);

            CellPosition[] actualConflicts = _engine.GetConflicts(board);
            HashSet<CellPosition> expectedConflicts = SudokuTestOracle.GetConflicts(board);

            Assert.Equal(expectedConflicts.Count, actualConflicts.Length);
            Assert.Equal(expectedConflicts, actualConflicts.ToHashSet());
            AssertRowMajorOrder(actualConflicts);
            AssertBoardsEqual(snapshot, board);

            bool actualComplete = _engine.IsComplete(board);
            bool expectedComplete = SudokuTestOracle.IsComplete(board);
            Assert.Equal(expectedComplete, actualComplete);
            AssertBoardsEqual(snapshot, board);

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (board[r, c] != 0)
                    {
                        continue;
                    }

                    for (int digit = 1; digit <= 9; digit++)
                    {
                        bool actualValid = _engine.IsValidMove(board, r, c, digit);
                        bool expectedValid = SudokuTestOracle.IsValidMove(board, r, c, digit);
                        Assert.Equal(expectedValid, actualValid);
                    }
                }
            }

            AssertBoardsEqual(snapshot, board);
        }
    }

    private static void AssertRowMajorOrder(CellPosition[] positions)
    {
        for (int i = 1; i < positions.Length; i++)
        {
            int prevKey = positions[i - 1].Row * 9 + positions[i - 1].Col;
            int currKey = positions[i].Row * 9 + positions[i].Col;
            Assert.True(prevKey < currKey, $"Conflicts not strictly row-major at index {i}.");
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
