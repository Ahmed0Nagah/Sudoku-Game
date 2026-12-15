using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Sudoku.Contracts;

namespace Sudoku.Functional;

/// <summary>
/// Immutable 9x9 Sudoku board backed by a flat <see cref="ImmutableArray{T}"/> of 81 cells.
/// </summary>
internal sealed record ImmutableBoard(ImmutableArray<int> Cells)
{
    internal const int Size = 9;
    internal const int BoxSize = 3;
    internal const int MaxDigit = 9;

    internal static readonly ImmutableArray<CellPosition> AllPositions =
        Enumerable.Range(0, Size)
            .SelectMany(row => Enumerable.Range(0, Size).Select(col => new CellPosition(row, col)))
            .ToImmutableArray();

    internal int Get(int row, int col) => Cells[row * Size + col];

    internal int Get(CellPosition pos) => Get(pos.Row, pos.Col);

    internal ImmutableBoard WithCell(int row, int col, int value) =>
        new(Cells.SetItem(row * Size + col, value));

    internal ImmutableBoard WithCell(CellPosition pos, int value) =>
        WithCell(pos.Row, pos.Col, value);

    internal IEnumerable<int> RowValues(int row) =>
        Enumerable.Range(0, Size).Select(col => Get(row, col));

    internal IEnumerable<int> ColumnValues(int col) =>
        Enumerable.Range(0, Size).Select(row => Get(row, col));

    internal IEnumerable<int> BoxValues(int row, int col)
    {
        int boxRow = (row / BoxSize) * BoxSize;
        int boxCol = (col / BoxSize) * BoxSize;

        return Enumerable.Range(boxRow, BoxSize)
            .SelectMany(r => Enumerable.Range(boxCol, BoxSize).Select(c => Get(r, c)));
    }

    private static readonly ImmutableArray<ImmutableArray<CellPosition>> PeerLookup =
        AllPositions
            .Select(origin =>
            {
                int boxRow = (origin.Row / BoxSize) * BoxSize;
                int boxCol = (origin.Col / BoxSize) * BoxSize;

                return AllPositions
                    .Where(p =>
                        (p.Row != origin.Row || p.Col != origin.Col) &&
                        (p.Row == origin.Row ||
                         p.Col == origin.Col ||
                         (p.Row >= boxRow && p.Row < boxRow + BoxSize &&
                          p.Col >= boxCol && p.Col < boxCol + BoxSize)))
                    .ToImmutableArray();
            })
            .ToImmutableArray();

    /// <summary>
    /// Returns all peer positions sharing a row, column, or 3x3 box with (<paramref name="row"/>, <paramref name="col"/>),
    /// excluding the cell itself.
    /// </summary>
    internal static ImmutableArray<CellPosition> PeerPositions(int row, int col) =>
        PeerLookup[row * Size + col];

    internal static ImmutableBoard FromArray(int[,] board)
    {
        BoardValidation.ValidateBoard(board);

        ImmutableArray<int> cells = AllPositions
            .Select(pos => board[pos.Row, pos.Col])
            .ToImmutableArray();

        return new ImmutableBoard(cells);
    }

    /// <summary>
    /// Materializes a fresh 9x9 <c>int[,]</c> at the <see cref="ISudokuEngine"/> contract boundary.
    /// </summary>
    internal int[,] ToArray()
    {
        int[,] result = new int[Size, Size];

        foreach (CellPosition pos in AllPositions)
        {
            result[pos.Row, pos.Col] = Get(pos);
        }

        return result;
    }
}
