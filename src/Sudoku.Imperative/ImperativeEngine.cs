using System;
using Sudoku.Contracts;

namespace Sudoku.Imperative;

/// <summary>
/// Imperative C# implementation of <see cref="ISudokuEngine"/>.
/// </summary>
public sealed class ImperativeEngine : ISudokuEngine
{
    /// <inheritdoc />
    public bool IsValidMove(int[,] board, int row, int col, int value)
    {
        BoardUtil.ValidateBoard(board);
        BoardUtil.ValidatePosition(row, col);
        BoardUtil.ValidateValue(value);

        if (value == 0)
        {
            return true;
        }

        return RuleChecker.CanPlace(board, row, col, value);
    }

    /// <inheritdoc />
    public CellPosition[] GetConflicts(int[,] board)
    {
        BoardUtil.ValidateBoard(board);
        return RuleChecker.FindConflicts(board);
    }

    /// <inheritdoc />
    public bool IsComplete(int[,] board)
    {
        BoardUtil.ValidateBoard(board);

        for (int row = 0; row < BoardUtil.Size; row++)
        {
            for (int col = 0; col < BoardUtil.Size; col++)
            {
                if (board[row, col] == 0)
                {
                    return false;
                }
            }
        }

        for (int row = 0; row < BoardUtil.Size; row++)
        {
            for (int col = 0; col < BoardUtil.Size; col++)
            {
                if (RuleChecker.HasConflict(board, row, col))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <inheritdoc />
    public SolveResult Solve(int[,] board)
    {
        throw new NotImplementedException();
    }
}
