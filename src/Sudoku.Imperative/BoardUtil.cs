using System;
using System.Text;

namespace Sudoku.Imperative;

/// <summary>
/// Internal imperative helper methods for validating, copying, parsing, and formatting 9x9 Sudoku boards.
/// </summary>
internal static class BoardUtil
{
    /// <summary>
    /// The number of rows and columns on a standard Sudoku board.
    /// </summary>
    internal const int Size = 9;

    /// <summary>
    /// The width and height of a single 3x3 Sudoku box.
    /// </summary>
    internal const int BoxSize = 3;

    /// <summary>
    /// The largest valid digit on a Sudoku board.
    /// </summary>
    internal const int MaxDigit = 9;

    /// <summary>
    /// Validates that <paramref name="board"/> is non-null, has dimensions 9x9,
    /// and contains only cell values from 0 to 9. Duplicate digits are allowed.
    /// </summary>
    /// <param name="board">The 9x9 Sudoku board to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="board"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="board"/> is not 9x9 or contains a cell value outside 0..9.
    /// </exception>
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

    /// <summary>
    /// Validates that a cell coordinate (<paramref name="row"/>, <paramref name="col"/>) lies within 0..8.
    /// </summary>
    /// <param name="row">The zero-based row index.</param>
    /// <param name="col">The zero-based column index.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="row"/> or <paramref name="col"/> is outside 0..8.
    /// </exception>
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

    /// <summary>
    /// Validates that a candidate cell <paramref name="value"/> lies within 0..9.
    /// </summary>
    /// <param name="value">The cell value (0 = empty, 1..9 = digit).</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="value"/> is outside 0..9.
    /// </exception>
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

    /// <summary>
    /// Creates an independent 9x9 copy of <paramref name="board"/> using explicit loops.
    /// </summary>
    /// <param name="board">The 9x9 Sudoku board to copy.</param>
    /// <returns>A newly allocated 9x9 <c>int[,]</c> containing the same cell values.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="board"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="board"/> is not 9x9 or contains a cell value outside 0..9.
    /// </exception>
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

    /// <summary>
    /// Parses a row-major Sudoku string into a 9x9 <c>int[,]</c> board, ignoring whitespace and newlines.
    /// </summary>
    /// <param name="text">
    /// The input string containing exactly 81 non-whitespace characters ('1'-'9', or '0'/'.' for empty).
    /// </param>
    /// <returns>A newly allocated 9x9 <c>int[,]</c> representing the parsed board.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">
    /// Thrown when the non-whitespace character count is not 81 or an invalid character is encountered.
    /// </exception>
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

    /// <summary>
    /// Validates <paramref name="board"/> and formats it as 9 lines of 9 characters ('.' for empty),
    /// separated by <c>"\n"</c>.
    /// </summary>
    /// <param name="board">The 9x9 Sudoku board to format.</param>
    /// <returns>A formatted string representation of the board.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="board"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="board"/> is not 9x9 or contains a cell value outside 0..9.
    /// </exception>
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
