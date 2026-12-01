namespace Sudoku.Contracts;

/// <summary>
/// Defines the shared contract for Sudoku validation and solving engines.
/// </summary>
/// <remarks>
/// Boards are represented as 9x9 <c>int[,]</c> arrays indexed as <c>[row, col]</c>
/// with zero-based indices (0 to 8), where <c>0</c> denotes an empty cell and <c>1</c>–<c>9</c>
/// denote placed digits.
/// No method on <see cref="ISudokuEngine"/> may modify its input <c>board</c> array.
/// <para>
/// Invalid input: Every method throws <see cref="System.ArgumentNullException"/> if <c>board</c> is <see langword="null"/>,
/// and throws <see cref="System.ArgumentException"/> if <c>board</c> is not 9x9 (<c>GetLength(0) != 9</c> or <c>GetLength(1) != 9</c>)
/// or contains any cell value outside <c>0..9</c>. <see cref="IsValidMove"/> additionally throws
/// <see cref="System.ArgumentOutOfRangeException"/> if <c>row</c> or <c>col</c> is outside <c>0..8</c>, or if <c>value</c> is outside <c>0..9</c>.
/// A well-formed board that violates Sudoku rules (duplicate digits) is valid input and never throws:
/// <see cref="IsValidMove"/> and <see cref="IsComplete"/> only return <see langword="false"/> to report rule violations or incompleteness
/// (never bad input), <see cref="GetConflicts"/> lists the conflicting cells, and <see cref="Solve"/> returns <c>Solved = false</c>
/// with an unchanged copy of the input board.
/// </para>
/// </remarks>
public interface ISudokuEngine
{
    /// <summary>
    /// Determines whether placing <paramref name="value"/> at (<paramref name="row"/>, <paramref name="col"/>)
    /// is valid according to Sudoku row, column, and 3x3 box rules.
    /// </summary>
    /// <param name="board">
    /// The 9x9 Sudoku board (<c>[row, col]</c>, 0 = empty). This method must not modify <paramref name="board"/>.
    /// </param>
    /// <param name="row">The zero-based row index (0 to 8).</param>
    /// <param name="col">The zero-based column index (0 to 8).</param>
    /// <param name="value">The candidate digit (1 to 9), or 0 to represent clearing the cell.</param>
    /// <returns>
    /// <see langword="true"/> if placing <paramref name="value"/> (1–9) at that cell creates no duplicate
    /// in its row, column, or 3x3 box while ignoring the cell's current content, or if <paramref name="value"/> is 0;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <remarks>No method may modify its input board.</remarks>
    /// <exception cref="System.ArgumentNullException">Thrown when <paramref name="board"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">
    /// Thrown when <paramref name="board"/> is not 9x9 (<c>GetLength(0) != 9</c> or <c>GetLength(1) != 9</c>)
    /// or contains any cell value outside <c>0..9</c>.
    /// </exception>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// Thrown when <paramref name="row"/> or <paramref name="col"/> is outside <c>0..8</c>,
    /// or when <paramref name="value"/> is outside <c>0..9</c>.
    /// </exception>
    bool IsValidMove(int[,] board, int row, int col, int value);

    /// <summary>
    /// Finds all non-empty cells on the board that participate in a duplicate in any row, column, or 3x3 box.
    /// </summary>
    /// <param name="board">
    /// The 9x9 Sudoku board (<c>[row, col]</c>, 0 = empty). This method must not modify <paramref name="board"/>.
    /// </param>
    /// <returns>
    /// An array of <see cref="CellPosition"/> values for all non-empty cells involved in a duplicate.
    /// </returns>
    /// <remarks>No method may modify its input board.</remarks>
    /// <exception cref="System.ArgumentNullException">Thrown when <paramref name="board"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">
    /// Thrown when <paramref name="board"/> is not 9x9 (<c>GetLength(0) != 9</c> or <c>GetLength(1) != 9</c>)
    /// or contains any cell value outside <c>0..9</c>.
    /// </exception>
    CellPosition[] GetConflicts(int[,] board);

    /// <summary>
    /// Determines whether the board is completely filled and satisfies all Sudoku rules.
    /// </summary>
    /// <param name="board">
    /// The 9x9 Sudoku board (<c>[row, col]</c>, 0 = empty). This method must not modify <paramref name="board"/>.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if every cell contains a digit from 1 to 9 and there are no duplicates
    /// in any row, column, or 3x3 box; otherwise, <see langword="false"/>.
    /// </returns>
    /// <remarks>No method may modify its input board.</remarks>
    /// <exception cref="System.ArgumentNullException">Thrown when <paramref name="board"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">
    /// Thrown when <paramref name="board"/> is not 9x9 (<c>GetLength(0) != 9</c> or <c>GetLength(1) != 9</c>)
    /// or contains any cell value outside <c>0..9</c>.
    /// </exception>
    bool IsComplete(int[,] board);

    /// <summary>
    /// Attempts to solve the given Sudoku board without modifying the input array.
    /// </summary>
    /// <param name="board">
    /// The 9x9 Sudoku board (<c>[row, col]</c>, 0 = empty). This method must not modify <paramref name="board"/>.
    /// </param>
    /// <returns>
    /// A <see cref="SolveResult"/> whose <see cref="SolveResult.Solved"/> property indicates whether a solution
    /// was found, and whose <see cref="SolveResult.Board"/> property is never <see langword="null"/> (containing
    /// a solved copy of the board if solvable, or an unchanged copy of the input board if unsolvable).
    /// </returns>
    /// <remarks>No method may modify its input board.</remarks>
    /// <exception cref="System.ArgumentNullException">Thrown when <paramref name="board"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">
    /// Thrown when <paramref name="board"/> is not 9x9 (<c>GetLength(0) != 9</c> or <c>GetLength(1) != 9</c>)
    /// or contains any cell value outside <c>0..9</c>.
    /// </exception>
    SolveResult Solve(int[,] board);
}
