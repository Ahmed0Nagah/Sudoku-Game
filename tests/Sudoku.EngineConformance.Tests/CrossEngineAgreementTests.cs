using System;
using System.Collections.Generic;
using System.Linq;
using Sudoku.Contracts;
using Sudoku.Game;
using Xunit;

namespace Sudoku.EngineConformance.Tests;

public class CrossEngineAgreementTests
{
    [Fact]
    public void AllRegisteredEngines_AgreeOnBankPuzzlesAnd300RandomBoards()
    {
        if (EngineRegistry.AllNames.Length < 2)
        {
            return;
        }

        for (int i = 0; i < EngineRegistry.AllNames.Length; i++)
        {
            for (int j = i + 1; j < EngineRegistry.AllNames.Length; j++)
            {
                ISudokuEngine engineA = EngineRegistry.Create(EngineRegistry.AllNames[i]);
                ISudokuEngine engineB = EngineRegistry.Create(EngineRegistry.AllNames[j]);

                foreach (PuzzleInfo puzzle in PuzzleBank.All)
                {
                    int[,] boardA = puzzle.CreateBoard();
                    int[,] boardB = puzzle.CreateBoard();

                    SolveResult resA = engineA.Solve(boardA);
                    SolveResult resB = engineB.Solve(boardB);

                    Assert.Equal(resA.Solved, resB.Solved);
                    AssertBoardsEqual(resA.Board, resB.Board);
                }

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

                    HashSet<CellPosition> conflictsA = engineA.GetConflicts(board).ToHashSet();
                    HashSet<CellPosition> conflictsB = engineB.GetConflicts(board).ToHashSet();
                    Assert.Equal(conflictsA, conflictsB);

                    Assert.Equal(engineA.IsComplete(board), engineB.IsComplete(board));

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
                                    engineA.IsValidMove(board, r, c, digit),
                                    engineB.IsValidMove(board, r, c, digit));
                            }
                        }
                    }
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
