using System;
using Xunit;

namespace Sudoku.Imperative.Tests;

public class BoardUtilTests
{
    private const string ClassicPuzzleCompact =
        "530070000" +
        "600195000" +
        "098000060" +
        "800060003" +
        "400803001" +
        "700020006" +
        "060000280" +
        "000419005" +
        "000080079";

    private const string ClassicPuzzleFormatted =
        "53..7....\n" +
        "6..195...\n" +
        ".98....6.\n" +
        "8...6...3\n" +
        "4..8.3..1\n" +
        "7...2...6\n" +
        ".6....28.\n" +
        "...419..5\n" +
        "....8..79";

    private static int[,] CreateClassicBoard()
    {
        return new int[9, 9]
        {
            { 5, 3, 0, 0, 7, 0, 0, 0, 0 },
            { 6, 0, 0, 1, 9, 5, 0, 0, 0 },
            { 0, 9, 8, 0, 0, 0, 0, 6, 0 },
            { 8, 0, 0, 0, 6, 0, 0, 0, 3 },
            { 4, 0, 0, 8, 0, 3, 0, 0, 1 },
            { 7, 0, 0, 0, 2, 0, 0, 0, 6 },
            { 0, 6, 0, 0, 0, 0, 2, 8, 0 },
            { 0, 0, 0, 4, 1, 9, 0, 0, 5 },
            { 0, 0, 0, 0, 8, 0, 0, 7, 9 },
        };
    }

    [Fact]
    public void Constants_MatchStandardSudokuDimensions()
    {
        Assert.Equal(9, BoardUtil.Size);
        Assert.Equal(3, BoardUtil.BoxSize);
    }

    [Fact]
    public void ValidateBoard_NullBoard_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => BoardUtil.ValidateBoard(null!));
    }

    [Theory]
    [InlineData(8, 9)]
    [InlineData(9, 8)]
    public void ValidateBoard_InvalidDimensions_ThrowsArgumentException(int rows, int cols)
    {
        int[,] board = new int[rows, cols];

        Assert.Throws<ArgumentException>(() => BoardUtil.ValidateBoard(board));
    }

    [Theory]
    [InlineData(2, 5, -1)]
    [InlineData(7, 3, 10)]
    public void ValidateBoard_CellOutOfRange_ThrowsArgumentExceptionWithRowAndCol(int row, int col, int value)
    {
        int[,] board = CreateClassicBoard();
        board[row, col] = value;

        ArgumentException ex = Assert.Throws<ArgumentException>(() => BoardUtil.ValidateBoard(board));

        Assert.Contains(row.ToString(), ex.Message);
        Assert.Contains(col.ToString(), ex.Message);
    }

    [Fact]
    public void ValidateBoard_ValidPuzzle_DoesNotThrow()
    {
        int[,] board = CreateClassicBoard();

        BoardUtil.ValidateBoard(board);
    }

    [Fact]
    public void ValidateBoard_BoardWithDuplicateDigits_DoesNotThrow()
    {
        int[,] board = CreateClassicBoard();
        board[0, 2] = 5; // Duplicate 5 in row 0, col 2 box 0

        BoardUtil.ValidateBoard(board);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 8)]
    [InlineData(8, 0)]
    [InlineData(8, 8)]
    public void ValidatePosition_BoundaryIndicesWithinRange_DoesNotThrow(int row, int col)
    {
        BoardUtil.ValidatePosition(row, col);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(9, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 9)]
    public void ValidatePosition_OutOfRangeIndices_ThrowsArgumentOutOfRangeException(int row, int col)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BoardUtil.ValidatePosition(row, col));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    public void ValidateValue_BoundaryValuesWithinRange_DoesNotThrow(int value)
    {
        BoardUtil.ValidateValue(value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10)]
    public void ValidateValue_OutOfRangeValues_ThrowsArgumentOutOfRangeException(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BoardUtil.ValidateValue(value));
    }

    [Fact]
    public void CopyBoard_CreatesIndependentCopyWithEqualContents()
    {
        int[,] original = CreateClassicBoard();

        int[,] copy = BoardUtil.CopyBoard(original);

        Assert.NotSame(original, copy);
        AssertBoardsEqual(original, copy);

        int originalCell = original[0, 2];
        copy[0, 2] = 4;

        Assert.Equal(originalCell, original[0, 2]);
        Assert.Equal(4, copy[0, 2]);
    }

    [Fact]
    public void ParseBoard_ValidCompactString_ParsesRowMajor()
    {
        int[,] parsed = BoardUtil.ParseBoard(ClassicPuzzleCompact);

        AssertBoardsEqual(CreateClassicBoard(), parsed);
    }

    [Fact]
    public void ParseBoard_WithWhitespaceNewlinesAndDots_ParsesCorrectly()
    {
        string textWithWhitespace =
            " 5 3 .   . 7 .   . . .\r\n" +
            "6.. 195 ...\n" +
            ".98 .... 6.\t\n" +
            "8.. .6. ..3\n" +
            "4.. 8.3 ..1\n" +
            "7.. .2. ..6\n" +
            ".6. ... 28.\n" +
            "... 419 ..5\n" +
            ".... 8.. 79 \n";

        int[,] parsed = BoardUtil.ParseBoard(textWithWhitespace);

        AssertBoardsEqual(CreateClassicBoard(), parsed);
    }

    [Fact]
    public void ParseBoard_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => BoardUtil.ParseBoard(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("530070000")]
    public void ParseBoard_WrongLength_ThrowsFormatException(string shortInput)
    {
        Assert.Throws<FormatException>(() => BoardUtil.ParseBoard(shortInput));
    }

    [Fact]
    public void ParseBoard_TooLong_ThrowsFormatException()
    {
        string tooLong = ClassicPuzzleCompact + "1";

        Assert.Throws<FormatException>(() => BoardUtil.ParseBoard(tooLong));
    }

    [Theory]
    [InlineData('x')]
    [InlineData('-')]
    [InlineData('|')]
    public void ParseBoard_InvalidCharacter_ThrowsFormatException(char badChar)
    {
        string invalid = badChar + ClassicPuzzleCompact.Substring(1);

        Assert.Throws<FormatException>(() => BoardUtil.ParseBoard(invalid));
    }

    [Fact]
    public void FormatBoard_ReturnsNineLinesOfNineCharsSeparatedByNewline()
    {
        int[,] board = CreateClassicBoard();

        string formatted = BoardUtil.FormatBoard(board);

        Assert.Equal(ClassicPuzzleFormatted, formatted);

        string[] lines = formatted.Split('\n');
        Assert.Equal(9, lines.Length);
        foreach (string line in lines)
        {
            Assert.Equal(9, line.Length);
        }
    }

    [Fact]
    public void ParseBoard_OfFormatBoard_RoundTrips()
    {
        int[,] original = CreateClassicBoard();

        int[,] roundTripped = BoardUtil.ParseBoard(BoardUtil.FormatBoard(original));

        AssertBoardsEqual(original, roundTripped);
    }

    private static void AssertBoardsEqual(int[,] expected, int[,] actual)
    {
        Assert.Equal(9, actual.GetLength(0));
        Assert.Equal(9, actual.GetLength(1));

        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                Assert.Equal(expected[row, col], actual[row, col]);
            }
        }
    }
}
