using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Sudoku.Contracts;

namespace Sudoku.Functional;

internal static class SudokuRules
{
    private static readonly ImmutableArray<int> Digits =
        Enumerable.Range(1, ImmutableBoard.MaxDigit).ToImmutableArray();

    internal static bool CanPlace(ImmutableBoard board, int row, int col, int value) =>
        value == 0 ||
        ImmutableBoard.PeerPositions(row, col)
            .All(peer => board.Get(peer) != value);

    internal static ImmutableArray<int> Candidates(ImmutableBoard board, CellPosition pos) =>
        Digits
            .Where(digit => CanPlace(board, pos.Row, pos.Col, digit))
            .ToImmutableArray();

    internal static bool HasConflict(ImmutableBoard board, CellPosition pos)
    {
        int value = board.Get(pos);
        return value != 0 &&
               ImmutableBoard.PeerPositions(pos.Row, pos.Col)
                   .Any(peer => board.Get(peer) == value);
    }

    internal static CellPosition[] FindConflicts(ImmutableBoard board) =>
        ImmutableBoard.AllPositions
            .Where(pos => HasConflict(board, pos))
            .ToArray();

    internal static bool IsComplete(ImmutableBoard board) =>
        ImmutableBoard.AllPositions
            .All(pos => board.Get(pos) != 0 && !HasConflict(board, pos));
}
