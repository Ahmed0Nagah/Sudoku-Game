using Sudoku.Contracts;

namespace Sudoku.Imperative;

internal static class RuleChecker
{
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

    internal static bool HasConflict(int[,] board, int row, int col)
    {
        int value = board[row, col];
        if (value == 0)
        {
            return false;
        }

        return !CanPlace(board, row, col, value);
    }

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
