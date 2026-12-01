namespace Sudoku.Contracts;

/// <summary>
/// Represents an immutable zero-based coordinate of a cell on a 9x9 Sudoku board.
/// </summary>
/// <param name="Row">The zero-based row index (0 to 8).</param>
/// <param name="Col">The zero-based column index (0 to 8).</param>
public readonly record struct CellPosition(int Row, int Col);
