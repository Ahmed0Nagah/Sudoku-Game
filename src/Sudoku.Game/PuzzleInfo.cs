using System;

namespace Sudoku.Game;

public sealed class PuzzleInfo
{
    private const int BoardSize = 9;
    private const int CellCount = BoardSize * BoardSize;

    public string Id { get; }

    public Difficulty Difficulty { get; }

    public string Givens { get; }

    public int GivenCount { get; }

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
