using System;
using System.Linq;

namespace Sudoku.Functional;

internal static class BoardValidation
{
    internal static Exception? CheckBoard(int[,]? board) =>
        board switch
        {
            null => new ArgumentNullException(nameof(board)),
            _ when board.GetLength(0) != ImmutableBoard.Size || board.GetLength(1) != ImmutableBoard.Size =>
                new ArgumentException(
                    $"Board must have dimensions {ImmutableBoard.Size}x{ImmutableBoard.Size}, " +
                    $"but was {board.GetLength(0)}x{board.GetLength(1)}.",
                    nameof(board)),
            _ => ImmutableBoard.AllPositions
                .Select(pos => (pos, value: board[pos.Row, pos.Col]))
                .Where(cell => cell.value < 0 || cell.value > ImmutableBoard.MaxDigit)
                .Select(cell => (Exception)new ArgumentException(
                    $"Board cell at row {cell.pos.Row}, col {cell.pos.Col} has invalid value " +
                    $"{cell.value}; expected 0..{ImmutableBoard.MaxDigit}.",
                    nameof(board)))
                .FirstOrDefault(),
        };

    internal static Exception? CheckPosition(int row, int col) =>
        (row, col) switch
        {
            (< 0 or >= ImmutableBoard.Size, _) =>
                new ArgumentOutOfRangeException(nameof(row), row, "Row index must be between 0 and 8."),
            (_, < 0 or >= ImmutableBoard.Size) =>
                new ArgumentOutOfRangeException(nameof(col), col, "Column index must be between 0 and 8."),
            _ => null,
        };

    internal static Exception? CheckValue(int value) =>
        value switch
        {
            < 0 or > ImmutableBoard.MaxDigit =>
                new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    $"Cell value must be between 0 and {ImmutableBoard.MaxDigit}."),
            _ => null,
        };

    internal static void ThrowIfInvalid(Exception? error)
    {
        if (error is not null)
        {
            throw error;
        }
    }
}
