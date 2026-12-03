using Sudoku.Contracts;

namespace Sudoku.Imperative;

/// <summary>
/// Unchecked imperative helper methods for checking Sudoku placement rules and conflicts.
/// Callers must guarantee that boards are non-null 9x9 arrays with cell values in 0..9,
/// coordinates are in 0..8, and candidate digits passed to <see cref="CanPlace"/> are in 1..9.
/// </summary>
internal static class RuleChecker
{
    /// <summary>
    /// Determines whether placing <paramref name="value"/> (1..9) at (<paramref name="row"/>, <paramref name="col"/>)
    /// creates no duplicate in the row, column, or 3x3 box, ignoring the cell's current content.
    /// </summary>
    /// <param name="board">A valid 9x9 Sudoku board.</param>
    /// <param name="row">A zero-based row index (0..8).</param>
    /// <param name="col">A zero-based column index (0..8).</param>
    /// <param name="value">A candidate digit (1..9).</param>
    /// <returns>
    /// <see langword="true"/> if no other cell in the same row, column, or 3x3 box holds <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    internal static bool CanPlace(int[,] board, int row, int col, int value)
    {
        for (int c = 0; c < BoardUtil.Size; c++)
        {
            if (c != col && board[row, c] == value)
            {
                return false;
            }
        }

        for (int r = 0; r < BoardUtil.Size; r++)
        {
            if (r != row && board[r, col] == value)
            {
                return false;
            }
        }

        int boxStartRow = (row / BoardUtil.BoxSize) * BoardUtil.BoxSize;
        int boxStartCol = (col / BoardUtil.BoxSize) * BoardUtil.BoxSize;

        for (int r = boxStartRow; r < boxStartRow + BoardUtil.BoxSize; r++)
        {
            for (int c = boxStartCol; c < boxStartCol + BoardUtil.BoxSize; c++)
            {
                if ((r != row || c != col) && board[r, c] == value)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>
    /// Determines whether the cell at (<paramref name="row"/>, <paramref name="col"/>) is non-empty
    /// and conflicts with at least one other cell in its row, column, or 3x3 box.
    /// </summary>
    /// <param name="board">A valid 9x9 Sudoku board.</param>
    /// <param name="row">A zero-based row index (0..8).</param>
    /// <param name="col">A zero-based column index (0..8).</param>
    /// <returns>
    /// <see langword="true"/> if the cell is non-empty and another cell in its row, column, or 3x3 box
    /// contains the same digit; otherwise, <see langword="false"/>.
    /// </returns>
    internal static bool HasConflict(int[,] board, int row, int col)
    {
        int value = board[row, col];
        if (value == 0)
        {
            return false;
        }

        return !CanPlace(board, row, col, value);
    }

    /// <summary>
    /// Collects every non-empty cell on <paramref name="board"/> that has a conflict,
    /// ordered row-major with each conflicting cell appearing once.
    /// </summary>
    /// <param name="board">A valid 9x9 Sudoku board.</param>
    /// <returns>An array of <see cref="CellPosition"/> values for all conflicting cells.</returns>
    internal static CellPosition[] FindConflicts(int[,] board)
    {
        int count = 0;
        for (int row = 0; row < BoardUtil.Size; row++)
        {
            for (int col = 0; col < BoardUtil.Size; col++)
            {
                if (HasConflict(board, row, col))
                {
                    count++;
                }
            }
        }

        CellPosition[] conflicts = new CellPosition[count];
        if (count == 0)
        {
            return conflicts;
        }

        int index = 0;
        for (int row = 0; row < BoardUtil.Size; row++)
        {
            for (int col = 0; col < BoardUtil.Size; col++)
            {
                if (HasConflict(board, row, col))
                {
                    conflicts[index] = new CellPosition(row, col);
                    index++;
                }
            }
        }

        return conflicts;
    }
}
