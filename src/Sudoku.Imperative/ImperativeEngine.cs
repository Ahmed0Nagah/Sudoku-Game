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
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public CellPosition[] GetConflicts(int[,] board)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public bool IsComplete(int[,] board)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public SolveResult Solve(int[,] board)
    {
        throw new NotImplementedException();
    }
}
