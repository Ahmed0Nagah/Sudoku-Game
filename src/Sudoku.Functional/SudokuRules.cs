using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Sudoku.Contracts;

namespace Sudoku.Functional;

/// <summary>
/// Pure functional Sudoku rule evaluation functions over <see cref="ImmutableBoard"/>.
/// </summary>
internal static class SudokuRules
{
    private static readonly ImmutableArray<int> Digits =
        Enumerable.Range(1, ImmutableBoard.MaxDigit).ToImmutableArray();

    /// <summary>
    /// Determines whether placing <paramref name="value"/> at (<paramref name="row"/>, <paramref name="col"/>)
    /// satisfies Sudoku rules while ignoring the target cell's current content.
    /// </summary>
    internal static bool CanPlace(ImmutableBoard board, int row, int col, int value) =>
        value == 0 ||
        ImmutableBoard.PeerPositions(row, col)
            .All(peer => board.Get(peer) != value);

    /// <summary>
    /// Returns the valid candidate digits (1..9) that can be placed at <paramref name="pos"/>.
    /// </summary>
    internal static ImmutableArray<int> Candidates(ImmutableBoard board, CellPosition pos) =>
        Digits
            .Where(digit => CanPlace(board, pos.Row, pos.Col, digit))
            .ToImmutableArray();

    /// <summary>
    /// Determines whether the non-empty cell at <paramref name="pos"/> conflicts with any peer.
    /// </summary>
    internal static bool HasConflict(ImmutableBoard board, CellPosition pos)
    {
        int value = board.Get(pos);
        return value != 0 &&
               ImmutableBoard.PeerPositions(pos.Row, pos.Col)
                   .Any(peer => board.Get(peer) == value);
    }

    /// <summary>
    /// Returns all non-empty cells participating in a conflict, once each, in strict row-major order.
    /// </summary>
    internal static CellPosition[] FindConflicts(ImmutableBoard board) =>
        ImmutableBoard.AllPositions
            .Where(pos => HasConflict(board, pos))
            .ToArray();

    /// <summary>
    /// Determines whether every cell contains a digit 1..9 and no conflicts exist.
    /// </summary>
    internal static bool IsComplete(ImmutableBoard board) =>
        ImmutableBoard.AllPositions
            .All(pos => board.Get(pos) != 0 && !HasConflict(board, pos));
}
