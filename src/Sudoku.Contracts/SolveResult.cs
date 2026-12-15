using System;

namespace Sudoku.Contracts;

public sealed class SolveResult
{
    public bool Solved { get; }

    public int[,] Board { get; }

    public SolveResult(bool solved, int[,] board)
    {
        ArgumentNullException.ThrowIfNull(board);
        Solved = solved;
        Board = board;
    }
}
