using System;

namespace Sudoku.Contracts;

/// <summary>
/// Represents the immutable outcome of a Sudoku solve operation.
/// </summary>
public sealed class SolveResult
{
    /// <summary>
    /// Gets a value indicating whether the board was successfully solved.
    /// </summary>
    public bool Solved { get; }

    /// <summary>
    /// Gets the resulting 9x9 board. This is never <see langword="null"/>:
    /// it contains the solved copy when <see cref="Solved"/> is <see langword="true"/>,
    /// or an unchanged copy of the input board when unsolvable.
    /// </summary>
    public int[,] Board { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SolveResult"/> class.
    /// </summary>
    /// <param name="solved">Whether a valid solution was found.</param>
    /// <param name="board">
    /// The resulting 9x9 board copy (indices <c>[row, col]</c> from 0, value 0 = empty).
    /// Must not be <see langword="null"/>.
    /// </param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="board"/> is <see langword="null"/>.</exception>
    public SolveResult(bool solved, int[,] board)
    {
        ArgumentNullException.ThrowIfNull(board);
        Solved = solved;
        Board = board;
    }
}
