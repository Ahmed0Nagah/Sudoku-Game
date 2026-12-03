using Sudoku.Contracts;

namespace Sudoku.Game.Tests;

/// <summary>
/// Hand-written <see cref="ISudokuEngine"/> test double that counts <see cref="Solve"/> calls,
/// optionally returns unsolvable results, and optionally mutates received board parameters to verify
/// defensive copying by <see cref="GameSession"/>.
/// </summary>
internal sealed class StubSudokuEngine : ISudokuEngine
{
    private readonly ISudokuEngine _inner;

    public bool ShouldSolve { get; set; } = true;
    public bool MutateReceivedBoard { get; set; }
    public int SolveCallCount { get; private set; }
    public int[,]? LastSolveInputBoard { get; private set; }

    public StubSudokuEngine(ISudokuEngine inner)
    {
        _inner = inner;
    }

    public bool IsValidMove(int[,] board, int row, int col, int value)
    {
        bool result = _inner.IsValidMove(board, row, col, value);
        if (MutateReceivedBoard)
        {
            board[0, 0] = 9;
        }

        return result;
    }

    public CellPosition[] GetConflicts(int[,] board)
    {
        CellPosition[] result = _inner.GetConflicts(board);
        if (MutateReceivedBoard)
        {
            board[0, 0] = 9;
        }

        return result;
    }

    public bool IsComplete(int[,] board)
    {
        bool result = _inner.IsComplete(board);
        if (MutateReceivedBoard)
        {
            board[0, 0] = 9;
        }

        return result;
    }

    public SolveResult Solve(int[,] board)
    {
        SolveCallCount++;
        LastSolveInputBoard = (int[,])board.Clone();

        if (!ShouldSolve)
        {
            int[,] unchanged = (int[,])board.Clone();
            if (MutateReceivedBoard)
            {
                board[0, 0] = 9;
            }

            return new SolveResult(false, unchanged);
        }

        SolveResult result = _inner.Solve(board);
        if (MutateReceivedBoard)
        {
            board[0, 0] = 9;
        }

        return result;
    }
}
