using System;
using System.Collections.Generic;
using System.Linq;
using Sudoku.Contracts;

namespace Sudoku.EngineConformance.Tests;

/// <summary>
/// Independent test-side oracle using LINQ and <see cref="HashSet{T}"/> over the 27 Sudoku units.
/// Copied from <c>tests/Sudoku.Imperative.Tests/SudokuTestOracle.cs</c> so the conformance suite
/// remains self-contained without taking a dependency on paradigm-specific test assemblies.
/// </summary>
internal static class SudokuTestOracle
{
    private static readonly IReadOnlyList<CellPosition[]> AllUnits = BuildAllUnits();

    internal static int[,] CreateSolvedFixture()
    {
        return new int[9, 9]
        {
            { 5, 3, 4, 6, 7, 8, 9, 1, 2 },
            { 6, 7, 2, 1, 9, 5, 3, 4, 8 },
            { 1, 9, 8, 3, 4, 2, 5, 6, 7 },
            { 8, 5, 9, 7, 6, 1, 4, 2, 3 },
            { 4, 2, 6, 8, 5, 3, 7, 9, 1 },
            { 7, 1, 3, 9, 2, 4, 8, 5, 6 },
            { 9, 6, 1, 5, 3, 7, 2, 8, 4 },
            { 2, 8, 7, 4, 1, 9, 6, 3, 5 },
            { 3, 4, 5, 2, 8, 6, 1, 7, 9 },
        };
    }

    internal static int[,] Parse81(string text)
    {
        int[,] board = new int[9, 9];
        for (int i = 0; i < 81; i++)
        {
            char ch = text[i];
            board[i / 9, i % 9] = ch == '.' || ch == '0' ? 0 : ch - '0';
        }

        return board;
    }

    internal static int[,] CloneBoard(int[,] board)
    {
        return (int[,])board.Clone();
    }

    internal static HashSet<CellPosition> GetConflicts(int[,] board)
    {
        return AllUnits
            .SelectMany(unit => unit
                .Where(pos => board[pos.Row, pos.Col] != 0)
                .GroupBy(pos => board[pos.Row, pos.Col])
                .Where(group => group.Count() > 1)
                .SelectMany(group => group))
            .ToHashSet();
    }

    internal static bool IsComplete(int[,] board)
    {
        bool allDigitsPresent = Enumerable.Range(0, 9)
            .SelectMany(r => Enumerable.Range(0, 9).Select(c => board[r, c]))
            .All(v => v >= 1 && v <= 9);

        if (!allDigitsPresent)
        {
            return false;
        }

        return AllUnits.All(unit =>
            unit.Select(pos => board[pos.Row, pos.Col]).ToHashSet().Count == 9);
    }

    internal static bool IsValidMove(int[,] board, int row, int col, int value)
    {
        if (value == 0)
        {
            return true;
        }

        int boxRow = (row / 3) * 3;
        int boxCol = (col / 3) * 3;

        IEnumerable<CellPosition> peers = Enumerable.Range(0, 9).Select(c => new CellPosition(row, c))
            .Concat(Enumerable.Range(0, 9).Select(r => new CellPosition(r, col)))
            .Concat(Enumerable.Range(0, 3).SelectMany(dr =>
                Enumerable.Range(0, 3).Select(dc => new CellPosition(boxRow + dr, boxCol + dc))))
            .Where(pos => pos.Row != row || pos.Col != col)
            .Distinct();

        return peers.All(pos => board[pos.Row, pos.Col] != value);
    }

    private static IReadOnlyList<CellPosition[]> BuildAllUnits()
    {
        List<CellPosition[]> units = new List<CellPosition[]>(27);

        units.AddRange(Enumerable.Range(0, 9).Select(r =>
            Enumerable.Range(0, 9).Select(c => new CellPosition(r, c)).ToArray()));

        units.AddRange(Enumerable.Range(0, 9).Select(c =>
            Enumerable.Range(0, 9).Select(r => new CellPosition(r, c)).ToArray()));

        units.AddRange(Enumerable.Range(0, 3).SelectMany(br =>
            Enumerable.Range(0, 3).Select(bc =>
                Enumerable.Range(0, 3).SelectMany(dr =>
                    Enumerable.Range(0, 3).Select(dc =>
                        new CellPosition(br * 3 + dr, bc * 3 + dc))).ToArray())));

        return units;
    }
}
