using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Sudoku.Contracts;
using Sudoku.Imperative;
using Xunit;
using Xunit.Abstractions;

namespace Sudoku.Game.Tests;

public class PuzzleBankTests
{
    private readonly ITestOutputHelper _output;

    public PuzzleBankTests(ITestOutputHelper output)
    {
        _output = output;
    }

    public static IEnumerable<object[]> AllPuzzles()
    {
        foreach (PuzzleInfo puzzle in PuzzleBank.All)
        {
            yield return new object[] { puzzle.Id };
        }
    }

    [Fact]
    public void PuzzleBank_Contains15PuzzlesWith5PerDifficultyUniqueIdsAndValidGivenCounts()
    {
        Assert.Equal(15, PuzzleBank.All.Count);
        Assert.Equal(15, PuzzleBank.All.Select(p => p.Id).Distinct().Count());
        Assert.Equal(5, PuzzleBank.All.Count(p => p.Difficulty == Difficulty.Easy));
        Assert.Equal(5, PuzzleBank.All.Count(p => p.Difficulty == Difficulty.Medium));
        Assert.Equal(5, PuzzleBank.All.Count(p => p.Difficulty == Difficulty.Hard));

        foreach (PuzzleInfo puzzle in PuzzleBank.All)
        {
            int actualGivens = puzzle.Givens.Count(c => c != '.');
            Assert.Equal(81, puzzle.Givens.Length);
            Assert.Equal(actualGivens, puzzle.GivenCount);

            (int min, int max) = puzzle.Difficulty switch
            {
                Difficulty.Easy => (36, 40),
                Difficulty.Medium => (30, 34),
                Difficulty.Hard => (22, 29),
                _ => throw new ArgumentOutOfRangeException(nameof(puzzle.Difficulty)),
            };

            Assert.InRange(puzzle.GivenCount, min, max);
        }
    }

    [Fact]
    public void CreateBoard_MatchesGivensAndReturnsFreshArrayPerCall()
    {
        PuzzleInfo puzzle = PuzzleBank.FindById("medium-1")!;
        int[,] board1 = puzzle.CreateBoard();
        int[,] board2 = puzzle.CreateBoard();

        Assert.NotSame(board1, board2);
        Assert.Equal(9, board1.GetLength(0));
        Assert.Equal(9, board1.GetLength(1));

        for (int i = 0; i < 81; i++)
        {
            char ch = puzzle.Givens[i];
            int expected = ch == '.' ? 0 : ch - '0';
            Assert.Equal(expected, board1[i / 9, i % 9]);
            Assert.Equal(expected, board2[i / 9, i % 9]);
        }

        board1[0, 2] = 9;
        Assert.Equal(0, board2[0, 2]);
    }

    [Theory]
    [MemberData(nameof(AllPuzzles))]
    public void EveryBankPuzzle_IsConflictFreeHasUniqueSolutionAndSolvesQuickly(string puzzleId)
    {
        PuzzleInfo? puzzle = PuzzleBank.FindById(puzzleId);
        Assert.NotNull(puzzle);

        int[,] board = puzzle.CreateBoard();
        ImperativeEngine engine = new ImperativeEngine();

        // Warm up JIT before timing this puzzle
        _ = engine.IsValidMove(board, 0, 0, board[0, 0]);
        _ = engine.Solve(new int[9, 9]);

        Assert.Empty(engine.GetConflicts(board));

        (int count, int[,]? uniqueSolution) = SudokuSolutionCounter.CountSolutionsUpToTwo(board);
        Assert.Equal(1, count);
        Assert.NotNull(uniqueSolution);

        Stopwatch sw = Stopwatch.StartNew();
        SolveResult result = engine.Solve(board);
        sw.Stop();

        Assert.True(result.Solved);
        Assert.True(SudokuSolutionCounter.IsValidCompleteBoard(result.Board));
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(5), $"{puzzleId} took {sw.Elapsed.TotalMilliseconds:F3} ms.");

        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (board[r, c] != 0)
                {
                    Assert.Equal(board[r, c], result.Board[r, c]);
                }
                Assert.Equal(uniqueSolution[r, c], result.Board[r, c]);
            }
        }

        _output.WriteLine($"{puzzle.Id} | {puzzle.Difficulty} | givens={puzzle.GivenCount} | solve={sw.Elapsed.TotalMilliseconds:F3} ms");
    }

    [Fact]
    public void FindById_And_GetByDifficulty_ReturnExpectedEntries()
    {
        PuzzleInfo? medium1 = PuzzleBank.FindById("medium-1");
        Assert.NotNull(medium1);
        Assert.Equal(Difficulty.Medium, medium1.Difficulty);
        Assert.Equal("53..7....6..195....98....6.8...6...34..8.3..17...2...6.6....28....419..5....8..79", medium1.Givens);

        PuzzleInfo? hard1 = PuzzleBank.FindById("hard-1");
        Assert.NotNull(hard1);
        Assert.Equal(Difficulty.Hard, hard1.Difficulty);
        Assert.Equal("1....7.9..3..2...8..96..5....53..9...1..8...26....4...3......1..4......7..7...3..", hard1.Givens);

        Assert.Null(PuzzleBank.FindById("unknown-99"));
        Assert.Null(PuzzleBank.FindById(""));
        Assert.Null(PuzzleBank.FindById(null!));

        PuzzleInfo[] easy = PuzzleBank.GetByDifficulty(Difficulty.Easy);
        PuzzleInfo[] medium = PuzzleBank.GetByDifficulty(Difficulty.Medium);
        PuzzleInfo[] hard = PuzzleBank.GetByDifficulty(Difficulty.Hard);

        Assert.Equal(5, easy.Length);
        Assert.Equal(5, medium.Length);
        Assert.Equal(5, hard.Length);
        Assert.All(easy, p => Assert.Equal(Difficulty.Easy, p.Difficulty));
        Assert.All(medium, p => Assert.Equal(Difficulty.Medium, p.Difficulty));
        Assert.All(hard, p => Assert.Equal(Difficulty.Hard, p.Difficulty));
    }

    [Fact]
    public void PuzzleInfoConstructor_RejectsInvalidArguments()
    {
        string valid81 = "53..7....6..195....98....6.8...6...34..8.3..17...2...6.6....28....419..5....8..79";
        string len80 = valid81.Substring(0, 80);
        string len82 = valid81 + ".";
        string badCharZero = "0" + valid81.Substring(1);
        string badCharLetter = "x" + valid81.Substring(1);

        Assert.Throws<ArgumentNullException>(() => new PuzzleInfo(null!, Difficulty.Easy, valid81));
        Assert.Throws<ArgumentException>(() => new PuzzleInfo(" ", Difficulty.Easy, valid81));
        Assert.Throws<ArgumentNullException>(() => new PuzzleInfo("test-1", Difficulty.Easy, null!));
        Assert.Throws<ArgumentException>(() => new PuzzleInfo("test-1", Difficulty.Easy, len80));
        Assert.Throws<ArgumentException>(() => new PuzzleInfo("test-1", Difficulty.Easy, len82));
        Assert.Throws<ArgumentException>(() => new PuzzleInfo("test-1", Difficulty.Easy, badCharZero));
        Assert.Throws<ArgumentException>(() => new PuzzleInfo("test-1", Difficulty.Easy, badCharLetter));
    }
}
