namespace Sudoku.Imperative;

/// <summary>
/// Unchecked iterative backtracking Sudoku solver.
/// Callers must guarantee that <c>board</c> is a valid 9x9 array whose given digits have no conflicts.
/// </summary>
internal static class Solver
{
    /// <summary>
    /// Attempts to solve <paramref name="board"/> iteratively in place.
    /// </summary>
    /// <param name="board">
    /// A valid 9x9 Sudoku board with no initial conflicts.
    /// Warning: this method modifies <paramref name="board"/> in place during the search.
    /// On <see langword="true"/>, <paramref name="board"/> contains the solved grid;
    /// on <see langword="false"/>, all originally empty cells are restored to 0 so
    /// <paramref name="board"/> matches its state on entry.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if a solution was found; otherwise, <see langword="false"/>.
    /// </returns>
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
