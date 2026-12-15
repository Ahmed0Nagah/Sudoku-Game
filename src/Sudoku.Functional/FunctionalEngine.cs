using Sudoku.Contracts;

namespace Sudoku.Functional;

/// <summary>
/// Functional C# implementation of <see cref="ISudokuEngine"/>.
/// </summary>
public sealed class FunctionalEngine : ISudokuEngine
{
    /// <inheritdoc />
    public bool IsValidMove(int[,] board, int row, int col, int value)
    {
        ImmutableBoard immutable = ImmutableBoard.FromArray(board);
        BoardValidation.ValidatePosition(row, col);
        BoardValidation.ValidateValue(value);

        return SudokuRules.CanPlace(immutable, row, col, value);
    }

    /// <inheritdoc />
    public CellPosition[] GetConflicts(int[,] board) =>
        SudokuRules.FindConflicts(ImmutableBoard.FromArray(board));

    /// <inheritdoc />
    public bool IsComplete(int[,] board) =>
        SudokuRules.IsComplete(ImmutableBoard.FromArray(board));

    /// <inheritdoc />
    public SolveResult Solve(int[,] board)
    {
        ImmutableBoard immutable = ImmutableBoard.FromArray(board);

        if (SudokuRules.FindConflicts(immutable).Length > 0)
        {
            return new SolveResult(false, immutable.ToArray());
        }

        return Solver.Solve(immutable) switch
        {
            ImmutableBoard solved => new SolveResult(true, solved.ToArray()),
            null => new SolveResult(false, immutable.ToArray()),
        };
    }
}
