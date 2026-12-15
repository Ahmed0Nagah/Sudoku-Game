using System;
using System.Text;

namespace Sudoku.Imperative;

internal static class BoardUtil
{
    internal const int Size = 9;

    internal const int BoxSize = 3;

    internal const int MaxDigit = 9;

    internal static void ValidateBoard(int[,] board)
    {
        ArgumentNullException.ThrowIfNull(board);

        if (board.GetLength(0) != Size || board.GetLength(1) != Size)
        {
            throw new ArgumentException(
                $"Board must have dimensions {Size}x{Size}, but was {board.GetLength(0)}x{board.GetLength(1)}.",
                nameof(board));
        }

        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                int cell = board[row, col];
                if (cell < 0 || cell > MaxDigit)
                {
                    throw new ArgumentException(
                        $"Board cell at row {row}, col {col} has invalid value {cell}; expected 0..{MaxDigit}.",
                        nameof(board));
                }
            }
        }
    }

    internal static void ValidatePosition(int row, int col)
    {
        if (row < 0 || row >= Size)
        {
            throw new ArgumentOutOfRangeException(
                nameof(row),
                row,
                "Row index must be between 0 and 8.");
        }

        if (col < 0 || col >= Size)
        {
            throw new ArgumentOutOfRangeException(
                nameof(col),
                col,
                "Column index must be between 0 and 8.");
        }
    }

    internal static void ValidateValue(int value)
    {
        if (value < 0 || value > MaxDigit)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                value,
                $"Cell value must be between 0 and {MaxDigit}.");
        }
    }

    internal static int[,] CopyBoard(int[,] board)
    {
        ValidateBoard(board);

        int[,] copy = new int[Size, Size];
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                copy[row, col] = board[row, col];
            }
        }

        return copy;
    }

    internal static int[,] ParseBoard(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        int[,] board = new int[Size, Size];
        int cellCount = 0;

        for (int i = 0; i < text.Length; i++)
        {
            char ch = text[i];
            if (char.IsWhiteSpace(ch))
            {
                continue;
            }

            int value;
            if (ch == '0' || ch == '.')
            {
                value = 0;
            }
            else if (ch >= '1' && ch <= '9')
            {
                value = ch - '0';
            }
            else
            {
                throw new FormatException(
                    $"Invalid board character '{ch}' at index {i}; expected '0'-'9' or '.'.");
            }

            if (cellCount >= Size * Size)
            {
                throw new FormatException(
                    "Board text contains more than 81 non-whitespace cells.");
            }

            int row = cellCount / Size;
            int col = cellCount % Size;
            board[row, col] = value;
            cellCount++;
        }

        if (cellCount != Size * Size)
        {
            throw new FormatException(
                $"Board text must contain exactly 81 non-whitespace cells, but found {cellCount}.");
        }

        return board;
    }

    internal static string FormatBoard(int[,] board)
    {
        ValidateBoard(board);

        StringBuilder builder = new StringBuilder(Size * Size + (Size - 1));
        for (int row = 0; row < Size; row++)
        {
            if (row > 0)
            {
                builder.Append('\n');
            }

            for (int col = 0; col < Size; col++)
            {
                int cell = board[row, col];
                if (cell == 0)
                {
                    builder.Append('.');
                }
                else
                {
                    builder.Append((char)('0' + cell));
                }
            }
        }

        return builder.ToString();
    }
}
