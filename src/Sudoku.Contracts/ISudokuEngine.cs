namespace Sudoku.Contracts;

public interface ISudokuEngine
{
    bool IsValidMove(int[,] board, int row, int col, int value);

    CellPosition[] GetConflicts(int[,] board);

    bool IsComplete(int[,] board);

    SolveResult Solve(int[,] board);
}
