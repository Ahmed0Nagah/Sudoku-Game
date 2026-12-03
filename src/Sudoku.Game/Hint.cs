namespace Sudoku.Game;

/// <summary>
/// Represents a single-cell hint produced by <see cref="GameSession.ApplyHint"/>.
/// </summary>
/// <param name="Row">The zero-based row index (0 to 8).</param>
/// <param name="Col">The zero-based column index (0 to 8).</param>
/// <param name="Value">The digit (1 to 9) placed into the cell.</param>
public readonly record struct Hint(int Row, int Col, int Value);
