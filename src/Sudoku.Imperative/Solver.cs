namespace Sudoku.Imperative;

internal static class Solver
{
    internal static bool TrySolveInPlace(int[,] board)
    {
        int[] emptyRows = new int[BoardUtil.Size * BoardUtil.Size];
        int[] emptyCols = new int[BoardUtil.Size * BoardUtil.Size];
        int emptyCount = 0;

        for (int row = 0; row < BoardUtil.Size; row++)
        {
            for (int col = 0; col < BoardUtil.Size; col++)
            {
                if (board[row, col] == 0)
                {
                    emptyRows[emptyCount] = row;
                    emptyCols[emptyCount] = col;
                    emptyCount++;
                }
            }
        }

        int position = 0;
        while (position >= 0 && position < emptyCount)
        {
            int row = emptyRows[position];
            int col = emptyCols[position];
            int startDigit = board[row, col] + 1;
            bool placed = false;

            for (int digit = startDigit; digit <= BoardUtil.MaxDigit; digit++)
            {
                if (RuleChecker.CanPlace(board, row, col, digit))
                {
                    board[row, col] = digit;
                    position++;
                    placed = true;
                    break;
                }
            }

            if (!placed)
            {
                board[row, col] = 0;
                position--;
            }
        }

        return position == emptyCount;
    }
}
