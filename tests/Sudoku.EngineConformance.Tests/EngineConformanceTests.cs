using System;
using System.Collections.Generic;
using System.Linq;
using Sudoku.Contracts;
using Sudoku.Game;
using Xunit;

namespace Sudoku.EngineConformance.Tests;

public class EngineConformanceTests
{
    private const string ClassicPuzzle =
        "53..7....6..195....98....6.8...6...34..8.3..17...2...6.6....28....419..5....8..79";

    private const string ExpectedClassicSolution =
        "534678912672195348198342567859761423426853791713924856961537284287419635345286179";

    public static IEnumerable<object[]> EngineAndPuzzleCases()
    {
        foreach (string engineName in EngineRegistry.AllNames)
        {
            foreach (PuzzleInfo puzzle in PuzzleBank.All)
            {
                yield return new object[] { engineName, puzzle.Id };
            }
        }
    }

    [Theory]
    [MemberData(nameof(EngineRegistry.EngineNames), MemberType = typeof(EngineRegistry))]
    public void IsValidMove_ChecksPlacementRulesAndPreservesBoard(string engineName)
    {
        ISudokuEngine engine = EngineRegistry.Create(engineName);

        // Empty cell with valid digit -> true
        int[,] board1 = SudokuTestOracle.CreateSolvedFixture();
        int missing = board1[4, 4];
        board1[4, 4] = 0;
        int[,] snap1 = SudokuTestOracle.CloneBoard(board1);
        Assert.True(engine.IsValidMove(board1, 4, 4, missing));
        AssertBoardsEqual(snap1, board1);

        // Row conflict -> false
        int[,] board2 = SudokuTestOracle.CreateSolvedFixture();
        board2[0, 0] = 0;
        int rowDup = board2[0, 8];
        int[,] snap2 = SudokuTestOracle.CloneBoard(board2);
        Assert.False(engine.IsValidMove(board2, 0, 0, rowDup));
        AssertBoardsEqual(snap2, board2);

        // Column conflict -> false
        int[,] board3 = SudokuTestOracle.CreateSolvedFixture();
        board3[0, 0] = 0;
        int colDup = board3[8, 0];
        int[,] snap3 = SudokuTestOracle.CloneBoard(board3);
        Assert.False(engine.IsValidMove(board3, 0, 0, colDup));
        AssertBoardsEqual(snap3, board3);

        // Box-only conflict (same 3x3 box, different row and col) -> false
        int[,] board4 = SudokuTestOracle.CreateSolvedFixture();
        board4[0, 0] = 0;
        int boxOnlyDup = board4[1, 1];
        int[,] snap4 = SudokuTestOracle.CloneBoard(board4);
        Assert.False(engine.IsValidMove(board4, 0, 0, boxOnlyDup));
        AssertBoardsEqual(snap4, board4);

        // Placing a cell's own current digit ignores current content -> true
        int[,] board5 = SudokuTestOracle.CreateSolvedFixture();
        int current = board5[2, 5];
        int[,] snap5 = SudokuTestOracle.CloneBoard(board5);
        Assert.True(engine.IsValidMove(board5, 2, 5, current));
        AssertBoardsEqual(snap5, board5);

        // Value 0 is always valid, even when board already has conflicts
        int[,] board6 = SudokuTestOracle.CreateSolvedFixture();
        board6[0, 1] = board6[0, 0];
        int[,] snap6 = SudokuTestOracle.CloneBoard(board6);
        Assert.True(engine.IsValidMove(board6, 0, 1, 0));
        Assert.True(engine.IsValidMove(board6, 4, 4, 0));
        AssertBoardsEqual(snap6, board6);
    }

    [Theory]
    [MemberData(nameof(EngineRegistry.EngineNames), MemberType = typeof(EngineRegistry))]
    public void GetConflicts_ReportsConflictsOnceInRowMajorOrderAndPreservesBoard(string engineName)
    {
        ISudokuEngine engine = EngineRegistry.Create(engineName);

        // Solved grid -> empty
        int[,] solved = SudokuTestOracle.CreateSolvedFixture();
        int[,] snapSolved = SudokuTestOracle.CloneBoard(solved);
        Assert.Empty(engine.GetConflicts(solved));
        AssertBoardsEqual(snapSolved, solved);

        // Empty board -> empty
        int[,] empty = new int[9, 9];
        int[,] snapEmpty = SudokuTestOracle.CloneBoard(empty);
        Assert.Empty(engine.GetConflicts(empty));
        AssertBoardsEqual(snapEmpty, empty);

        // Two equal digits in a row -> exact 2 cells
        int[,] rowConflict = new int[9, 9];
        rowConflict[3, 1] = 7;
        rowConflict[3, 8] = 7;
        int[,] snapRow = SudokuTestOracle.CloneBoard(rowConflict);
        Assert.Equal(
            new[] { new CellPosition(3, 1), new CellPosition(3, 8) },
            engine.GetConflicts(rowConflict));
        AssertBoardsEqual(snapRow, rowConflict);

        // Box-only conflict -> exact 2 cells
        int[,] boxConflict = new int[9, 9];
        boxConflict[6, 6] = 4;
        boxConflict[8, 7] = 4;
        int[,] snapBox = SudokuTestOracle.CloneBoard(boxConflict);
        Assert.Equal(
            new[] { new CellPosition(6, 6), new CellPosition(8, 7) },
            engine.GetConflicts(boxConflict));
        AssertBoardsEqual(snapBox, boxConflict);

        // Cell conflicting in row, col, and box appears once, in row-major order
        int[,] multiConflict = new int[9, 9];
        multiConflict[0, 0] = 9;
        multiConflict[0, 5] = 9;
        multiConflict[2, 2] = 9;
        multiConflict[5, 0] = 9;
        int[,] snapMulti = SudokuTestOracle.CloneBoard(multiConflict);
        CellPosition[] conflicts = engine.GetConflicts(multiConflict);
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
        AssertBoardsEqual(snapMulti, multiConflict);
    }

    [Theory]
    [MemberData(nameof(EngineRegistry.EngineNames), MemberType = typeof(EngineRegistry))]
    public void IsComplete_ChecksFullValidGridsAndPreservesBoard(string engineName)
    {
        ISudokuEngine engine = EngineRegistry.Create(engineName);

        int[,] solved = SudokuTestOracle.CreateSolvedFixture();
        int[,] snapSolved = SudokuTestOracle.CloneBoard(solved);
        Assert.True(engine.IsComplete(solved));
        AssertBoardsEqual(snapSolved, solved);

        int[,] oneEmpty = SudokuTestOracle.CreateSolvedFixture();
        oneEmpty[8, 8] = 0;
        int[,] snapOneEmpty = SudokuTestOracle.CloneBoard(oneEmpty);
        Assert.False(engine.IsComplete(oneEmpty));
        AssertBoardsEqual(snapOneEmpty, oneEmpty);

        int[,] swapped = SudokuTestOracle.CreateSolvedFixture();
        (swapped[0, 0], swapped[0, 1]) = (swapped[0, 1], swapped[0, 0]);
        int[,] snapSwapped = SudokuTestOracle.CloneBoard(swapped);
        Assert.False(engine.IsComplete(swapped));
        AssertBoardsEqual(snapSwapped, swapped);

        int[,] empty = new int[9, 9];
        int[,] snapEmpty = SudokuTestOracle.CloneBoard(empty);
        Assert.False(engine.IsComplete(empty));
        AssertBoardsEqual(snapEmpty, empty);
    }

    [Theory]
    [MemberData(nameof(EngineRegistry.EngineNames), MemberType = typeof(EngineRegistry))]
    public void Solve_HandlesSolvableUnsolvableRepeatedCallsAndImmutability(string engineName)
    {
        ISudokuEngine engine = EngineRegistry.Create(engineName);

        // Classic puzzle -> expected exact solution
        int[,] classic = SudokuTestOracle.Parse81(ClassicPuzzle);
        int[,] snapClassic = SudokuTestOracle.CloneBoard(classic);
        int[,] expectedClassic = SudokuTestOracle.Parse81(ExpectedClassicSolution);
        SolveResult classicResult = engine.Solve(classic);
        Assert.True(classicResult.Solved);
        Assert.NotNull(classicResult.Board);
        Assert.NotSame(classic, classicResult.Board);
        AssertBoardsEqual(expectedClassic, classicResult.Board);
        AssertBoardsEqual(snapClassic, classic);

        // Already solved board -> Solved true, equal copy, different reference
        int[,] alreadySolved = SudokuTestOracle.CreateSolvedFixture();
        int[,] snapSolved = SudokuTestOracle.CloneBoard(alreadySolved);
        SolveResult solvedResult = engine.Solve(alreadySolved);
        Assert.True(solvedResult.Solved);
        Assert.NotSame(alreadySolved, solvedResult.Board);
        AssertBoardsEqual(snapSolved, solvedResult.Board);
        AssertBoardsEqual(snapSolved, alreadySolved);

        // Empty board -> any oracle-valid solved grid
        int[,] empty = new int[9, 9];
        int[,] snapEmpty = SudokuTestOracle.CloneBoard(empty);
        SolveResult emptyResult = engine.Solve(empty);
        Assert.True(emptyResult.Solved);
        Assert.NotSame(empty, emptyResult.Board);
        Assert.True(SudokuTestOracle.IsComplete(emptyResult.Board));
        AssertBoardsEqual(snapEmpty, empty);

        // Duplicate givens -> Solved false, unchanged copy, no exception
        int[,] duplicate = new int[9, 9];
        duplicate[0, 0] = 5;
        duplicate[0, 4] = 5;
        int[,] snapDup = SudokuTestOracle.CloneBoard(duplicate);
        SolveResult dupResult = engine.Solve(duplicate);
        Assert.False(dupResult.Solved);
        Assert.NotSame(duplicate, dupResult.Board);
        AssertBoardsEqual(snapDup, dupResult.Board);
        AssertBoardsEqual(snapDup, duplicate);

        // Consistent but unsolvable board: row 0 = 12345678. and (1,8) = 9
        int[,] unsolvable = new int[9, 9];
        for (int c = 0; c < 8; c++)
        {
            unsolvable[0, c] = c + 1;
        }
        unsolvable[1, 8] = 9;
        int[,] snapUnsolvable = SudokuTestOracle.CloneBoard(unsolvable);
        SolveResult unsolvableResult = engine.Solve(unsolvable);
        Assert.False(unsolvableResult.Solved);
        Assert.NotSame(unsolvable, unsolvableResult.Board);
        AssertBoardsEqual(snapUnsolvable, unsolvableResult.Board);
        AssertBoardsEqual(snapUnsolvable, unsolvable);

        // Solving twice on the same input yields equal results and distinct arrays
        SolveResult repeat1 = engine.Solve(classic);
        SolveResult repeat2 = engine.Solve(classic);
        Assert.Equal(repeat1.Solved, repeat2.Solved);
        Assert.NotSame(repeat1.Board, repeat2.Board);
        AssertBoardsEqual(repeat1.Board, repeat2.Board);
        AssertBoardsEqual(snapClassic, classic);
    }

    [Theory]
    [MemberData(nameof(EngineRegistry.EngineNames), MemberType = typeof(EngineRegistry))]
    public void AllMethods_ThrowExactContractExceptionTypesOnInvalidInput(string engineName)
    {
        ISudokuEngine engine = EngineRegistry.Create(engineName);

        int[,] validBoard = SudokuTestOracle.CreateSolvedFixture();
        int[,] snapValid = SudokuTestOracle.CloneBoard(validBoard);

        int[,] cell10Board = SudokuTestOracle.CreateSolvedFixture();
        cell10Board[3, 4] = 10;
        int[,] snapCell10 = SudokuTestOracle.CloneBoard(cell10Board);

        int[,] cellNegBoard = SudokuTestOracle.CreateSolvedFixture();
        cellNegBoard[6, 1] = -1;
        int[,] snapCellNeg = SudokuTestOracle.CloneBoard(cellNegBoard);

        // Null board -> exact ArgumentNullException
        Assert.Throws<ArgumentNullException>(() => engine.IsValidMove(null!, 0, 0, 1));
        Assert.Throws<ArgumentNullException>(() => engine.GetConflicts(null!));
        Assert.Throws<ArgumentNullException>(() => engine.IsComplete(null!));
        Assert.Throws<ArgumentNullException>(() => engine.Solve(null!));

        // 8x9 and 9x8 boards -> exact ArgumentException
        Assert.Throws<ArgumentException>(() => engine.IsValidMove(new int[8, 9], 0, 0, 1));
        Assert.Throws<ArgumentException>(() => engine.IsValidMove(new int[9, 8], 0, 0, 1));
        Assert.Throws<ArgumentException>(() => engine.GetConflicts(new int[8, 9]));
        Assert.Throws<ArgumentException>(() => engine.GetConflicts(new int[9, 8]));
        Assert.Throws<ArgumentException>(() => engine.IsComplete(new int[8, 9]));
        Assert.Throws<ArgumentException>(() => engine.IsComplete(new int[9, 8]));
        Assert.Throws<ArgumentException>(() => engine.Solve(new int[8, 9]));
        Assert.Throws<ArgumentException>(() => engine.Solve(new int[9, 8]));

        // Cell values 10 and -1 -> exact ArgumentException
        Assert.Throws<ArgumentException>(() => engine.IsValidMove(cell10Board, 0, 0, 1));
        Assert.Throws<ArgumentException>(() => engine.IsValidMove(cellNegBoard, 0, 0, 1));
        Assert.Throws<ArgumentException>(() => engine.GetConflicts(cell10Board));
        Assert.Throws<ArgumentException>(() => engine.GetConflicts(cellNegBoard));
        Assert.Throws<ArgumentException>(() => engine.IsComplete(cell10Board));
        Assert.Throws<ArgumentException>(() => engine.IsComplete(cellNegBoard));
        Assert.Throws<ArgumentException>(() => engine.Solve(cell10Board));
        Assert.Throws<ArgumentException>(() => engine.Solve(cellNegBoard));

        // IsValidMove row/col/value out of range -> exact ArgumentOutOfRangeException
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.IsValidMove(validBoard, -1, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.IsValidMove(validBoard, 9, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.IsValidMove(validBoard, 0, -1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.IsValidMove(validBoard, 0, 9, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.IsValidMove(validBoard, 0, 0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.IsValidMove(validBoard, 0, 0, 10));

        AssertBoardsEqual(snapValid, validBoard);
        AssertBoardsEqual(snapCell10, cell10Board);
        AssertBoardsEqual(snapCellNeg, cellNegBoard);
    }

    [Theory]
    [MemberData(nameof(EngineRegistry.EngineNames), MemberType = typeof(EngineRegistry))]
    public void RandomizedCrossCheck_300Boards_MatchesIndependentOracle(string engineName)
    {
        ISudokuEngine engine = EngineRegistry.Create(engineName);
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

            CellPosition[] actualConflicts = engine.GetConflicts(board);
            HashSet<CellPosition> expectedConflicts = SudokuTestOracle.GetConflicts(board);
            Assert.Equal(expectedConflicts.Count, actualConflicts.Length);
            Assert.Equal(expectedConflicts, actualConflicts.ToHashSet());
            AssertRowMajorOrder(actualConflicts);
            AssertBoardsEqual(snapshot, board);

            Assert.Equal(SudokuTestOracle.IsComplete(board), engine.IsComplete(board));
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
                        Assert.Equal(
                            SudokuTestOracle.IsValidMove(board, r, c, digit),
                            engine.IsValidMove(board, r, c, digit));
                    }
                }
            }

            AssertBoardsEqual(snapshot, board);
        }
    }

    [Theory]
    [MemberData(nameof(EngineAndPuzzleCases))]
    public void PuzzleBank_All15Puzzles_AreSolvedCorrectlyToUniqueSolution(string engineName, string puzzleId)
    {
        ISudokuEngine engine = EngineRegistry.Create(engineName);
        PuzzleInfo puzzle = PuzzleBank.FindById(puzzleId)!;
        int[,] board = puzzle.CreateBoard();
        int[,] snapshot = SudokuTestOracle.CloneBoard(board);

        var (count, uniqueSolution) = SudokuSolutionCounter.CountSolutionsUpToTwo(board);
        Assert.Equal(1, count);
        Assert.NotNull(uniqueSolution);

        Assert.Empty(engine.GetConflicts(board));
        Assert.False(engine.IsComplete(board));

        SolveResult result = engine.Solve(board);
        Assert.True(result.Solved);
        Assert.NotSame(board, result.Board);
        Assert.True(SudokuTestOracle.IsComplete(result.Board));
        Assert.True(engine.IsComplete(result.Board));
        AssertGivensPreserved(snapshot, result.Board);
        AssertBoardsEqual(uniqueSolution, result.Board);
        AssertBoardsEqual(snapshot, board);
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

    private static void AssertGivensPreserved(int[,] inputBoard, int[,] solvedBoard)
    {
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (inputBoard[r, c] != 0)
                {
                    Assert.Equal(inputBoard[r, c], solvedBoard[r, c]);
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
