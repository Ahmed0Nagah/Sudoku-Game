using Sudoku.Contracts;

namespace Sudoku.Functional;

public sealed class FunctionalEngine : ISudokuEngine
{
    public bool IsValidMove(int[,] board, int row, int col, int value)
    {
        ImmutableBoard immutable = ImmutableBoard.FromArray(board);
        BoardValidation.ThrowIfInvalid(
            BoardValidation.CheckPosition(row, col) ?? BoardValidation.CheckValue(value));

        return SudokuRules.CanPlace(immutable, row, col, value);
    }

    public CellPosition[] GetConflicts(int[,] board) =>
        SudokuRules.FindConflicts(ImmutableBoard.FromArray(board));

    public bool IsComplete(int[,] board) =>
        SudokuRules.IsComplete(ImmutableBoard.FromArray(board));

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
