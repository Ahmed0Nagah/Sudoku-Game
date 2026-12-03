using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Sudoku.EngineConformance.Tests;

/// <summary>
/// Independent test-side Sudoku validity checker and unique-solution counter (stops at 2).
/// Copied from <c>tests/Sudoku.Game.Tests/SudokuSolutionCounter.cs</c> so the conformance suite
/// remains self-contained without depending on <c>Sudoku.Game.Tests</c>.
/// </summary>
internal static class SudokuSolutionCounter
{
    internal static bool IsValidCompleteBoard(int[,] board)
    {
        if (board.GetLength(0) != 9 || board.GetLength(1) != 9)
        {
            return false;
        }

        int[] expectedDigits = Enumerable.Range(1, 9).ToArray();

        for (int r = 0; r < 9; r++)
        {
            HashSet<int> rowSet = Enumerable.Range(0, 9).Select(c => board[r, c]).ToHashSet();
            if (!rowSet.SetEquals(expectedDigits))
            {
                return false;
            }
        }

        for (int c = 0; c < 9; c++)
        {
            HashSet<int> colSet = Enumerable.Range(0, 9).Select(r => board[r, c]).ToHashSet();
            if (!colSet.SetEquals(expectedDigits))
            {
                return false;
            }
        }

        for (int br = 0; br < 3; br++)
        {
            for (int bc = 0; bc < 3; bc++)
            {
                HashSet<int> boxSet = Enumerable.Range(0, 3)
                    .SelectMany(dr => Enumerable.Range(0, 3).Select(dc => board[br * 3 + dr, bc * 3 + dc]))
                    .ToHashSet();
                if (!boxSet.SetEquals(expectedDigits))
                {
                    return false;
                }
            }
        }

        return true;
    }

    internal static (int Count, int[,]? FirstSolution) CountSolutionsUpToTwo(int[,] board)
    {
        int[,] work = (int[,])board.Clone();
        int[] rowMasks = new int[9];
        int[] colMasks = new int[9];
        int[] boxMasks = new int[9];

        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                int v = work[r, c];
                if (v == 0)
                {
                    continue;
                }

                if (v < 1 || v > 9)
                {
                    return (0, null);
                }

                int bit = 1 << v;
                int b = (r / 3) * 3 + (c / 3);
                if ((rowMasks[r] & bit) != 0 || (colMasks[c] & bit) != 0 || (boxMasks[b] & bit) != 0)
                {
                    return (0, null);
                }

                rowMasks[r] |= bit;
                colMasks[c] |= bit;
                boxMasks[b] |= bit;
            }
        }

        int count = 0;
        int[,]? firstSolution = null;
        Search(work, rowMasks, colMasks, boxMasks, ref count, ref firstSolution);
        return (count, firstSolution);
    }

    private static void Search(
        int[,] work,
        int[] rowMasks,
        int[] colMasks,
        int[] boxMasks,
        ref int count,
        ref int[,]? firstSolution)
    {
        if (count >= 2)
        {
            return;
        }

        int bestRow = -1;
        int bestCol = -1;
        int bestCandidates = 0;
        int bestCount = 10;

        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (work[r, c] != 0)
                {
                    continue;
                }

                int b = (r / 3) * 3 + (c / 3);
                int used = rowMasks[r] | colMasks[c] | boxMasks[b];
                int candidates = (~used) & 0x3FE; // Bits 1..9
                int candCount = BitOperations.PopCount((uint)candidates);

                if (candCount == 0)
                {
                    return;
                }

                if (candCount < bestCount)
                {
                    bestCount = candCount;
                    bestRow = r;
                    bestCol = c;
                    bestCandidates = candidates;
                    if (candCount == 1)
                    {
                        break;
                    }
                }
            }

            if (bestCount == 1)
            {
                break;
            }
        }

        if (bestRow == -1)
        {
            count++;
            firstSolution ??= (int[,])work.Clone();
            return;
        }

        int bestBox = (bestRow / 3) * 3 + (bestCol / 3);
        int remaining = bestCandidates;
        while (remaining != 0)
        {
            int digit = BitOperations.TrailingZeroCount(remaining);
            int bit = 1 << digit;
            remaining &= remaining - 1;

            work[bestRow, bestCol] = digit;
            rowMasks[bestRow] |= bit;
            colMasks[bestCol] |= bit;
            boxMasks[bestBox] |= bit;

            Search(work, rowMasks, colMasks, boxMasks, ref count, ref firstSolution);

            work[bestRow, bestCol] = 0;
            rowMasks[bestRow] &= ~bit;
            colMasks[bestCol] &= ~bit;
            boxMasks[bestBox] &= ~bit;

            if (count >= 2)
            {
                return;
            }
        }
    }
}
