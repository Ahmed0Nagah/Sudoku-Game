using System;
using System.Linq;

namespace Sudoku.Functional;

/// <summary>
/// Pure boundary validation helpers enforcing the <see cref="Sudoku.Contracts.ISudokuEngine"/> contract.
/// </summary>
internal static class BoardValidation
{
    internal static void ValidateBoard(int[,] board)
    {
        ArgumentNullException.ThrowIfNull(board);

        if (board.GetLength(0) != ImmutableBoard.Size || board.GetLength(1) != ImmutableBoard.Size)
        {
            throw new ArgumentException(
                $"Board must have dimensions {ImmutableBoard.Size}x{ImmutableBoard.Size}, " +
                $"but was {board.GetLength(0)}x{board.GetLength(1)}.",
                nameof(board));
        }

        var invalidCell = ImmutableBoard.AllPositions
            .Select(pos => (pos, value: board[pos.Row, pos.Col]))
            .FirstOrDefault(cell => cell.value < 0 || cell.value > ImmutableBoard.MaxDigit);

        if (invalidCell.value < 0 || invalidCell.value > ImmutableBoard.MaxDigit)
        {
            throw new ArgumentException(
                $"Board cell at row {invalidCell.pos.Row}, col {invalidCell.pos.Col} has invalid value " +
                $"{invalidCell.value}; expected 0..{ImmutableBoard.MaxDigit}.",
                nameof(board));
        }
    }

    internal static void ValidatePosition(int row, int col)
    {
        if (row < 0 || row >= ImmutableBoard.Size)
        {
            throw new ArgumentOutOfRangeException(nameof(row), row, "Row index must be between 0 and 8.");
        }

        if (col < 0 || col >= ImmutableBoard.Size)
        {
            throw new ArgumentOutOfRangeException(nameof(col), col, "Column index must be between 0 and 8.");
        }
    }

    internal static void ValidateValue(int value)
    {
        if (value < 0 || value > ImmutableBoard.MaxDigit)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                value,
                $"Cell value must be between 0 and {ImmutableBoard.MaxDigit}.");
        }
    }
}
