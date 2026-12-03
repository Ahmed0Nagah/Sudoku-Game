using System;

namespace Sudoku.Game;

/// <summary>
/// Immutable metadata and grid definition for a 9x9 Sudoku puzzle.
/// </summary>
public sealed class PuzzleInfo
{
    private const int BoardSize = 9;
    private const int CellCount = BoardSize * BoardSize;

    /// <summary>
    /// Gets the unique identifier of this puzzle (for example, <c>"easy-1"</c>).
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets the difficulty level of this puzzle.
    /// </summary>
    public Difficulty Difficulty { get; }

    /// <summary>
    /// Gets the 81-character row-major puzzle string (<c>'1'</c>–<c>'9'</c> for givens, <c>'.'</c> for empty cells).
    /// </summary>
    public string Givens { get; }

    /// <summary>
    /// Gets the number of non-empty given digits in <see cref="Givens"/>.
    /// </summary>
    public int GivenCount { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="PuzzleInfo"/> class.
    /// </summary>
    /// <param name="id">Unique non-empty puzzle identifier.</param>
    /// <param name="difficulty">Difficulty classification of the puzzle.</param>
    /// <param name="givens">
    /// An 81-character row-major string where each character is <c>'1'</c>–<c>'9'</c> for a given digit
    /// or <c>'.'</c> for an empty cell.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="id"/> or <paramref name="givens"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="id"/> is empty/whitespace, <paramref name="givens"/> is not 81 characters long,
    /// or <paramref name="givens"/> contains any character other than <c>'1'</c>–<c>'9'</c> or <c>'.'</c>.
    /// </exception>
    public PuzzleInfo(string id, Difficulty difficulty, string givens)
    {
        ArgumentNullException.ThrowIfNull(id);
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Puzzle id cannot be empty or whitespace.", nameof(id));
        }

        ArgumentNullException.ThrowIfNull(givens);
        if (givens.Length != CellCount)
        {
            throw new ArgumentException(
                $"Givens must be exactly {CellCount} characters long, but was {givens.Length}.",
                nameof(givens));
        }

        int givenCount = 0;
        for (int i = 0; i < CellCount; i++)
        {
            char ch = givens[i];
            if (ch >= '1' && ch <= '9')
            {
                givenCount++;
            }
            else if (ch != '.')
            {
                throw new ArgumentException(
                    $"Invalid character '{ch}' at index {i}; expected '1'-'9' or '.'.",
                    nameof(givens));
            }
        }

        Id = id;
        Difficulty = difficulty;
        Givens = givens;
        GivenCount = givenCount;
    }

    /// <summary>
    /// Creates a new 9x9 <c>int[,]</c> board populated from <see cref="Givens"/> (<c>0</c> = empty).
    /// </summary>
    /// <returns>A freshly allocated 9x9 array on every call.</returns>
    public int[,] CreateBoard()
    {
        int[,] board = new int[BoardSize, BoardSize];
        for (int i = 0; i < CellCount; i++)
        {
            char ch = Givens[i];
            board[i / BoardSize, i % BoardSize] = ch == '.' ? 0 : ch - '0';
        }

        return board;
    }
}
