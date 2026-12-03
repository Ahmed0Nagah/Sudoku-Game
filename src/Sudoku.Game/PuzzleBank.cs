using System;
using System.Collections.Generic;

namespace Sudoku.Game;

/// <summary>
/// Provides access to the built-in curated bank of Sudoku puzzles.
/// </summary>
public static class PuzzleBank
{
    private static readonly PuzzleInfo[] s_puzzles = new PuzzleInfo[]
    {
        new PuzzleInfo("easy-1", Difficulty.Easy, "..8.52497.259....397.1.3.62381.769.54.7.9.138.....8....46.2..8....56.27...2..1..."),
        new PuzzleInfo("easy-2", Difficulty.Easy, "...6...2964.93.7...2.1..84.46.39817.571.2..833....72..2...51.....4..351.7.5...6.2"),
        new PuzzleInfo("easy-3", Difficulty.Easy, "4.2..3..57..18.4...5...976..4.367....1....63..73...25..8..1...6..745.1.2..9736548"),
        new PuzzleInfo("easy-4", Difficulty.Easy, "769.425.1..3.7.82.4.251...76.1......3754..91...896...3.......7...728.....1.39..48"),
        new PuzzleInfo("easy-5", Difficulty.Easy, "..2.843..8456.......6.194..4.8....169.....58.67.84.2......3617....72.84.2..45..9."),
        new PuzzleInfo("medium-1", Difficulty.Medium, "53..7....6..195....98....6.8...6...34..8.3..17...2...6.6....28....419..5....8..79"),
        new PuzzleInfo("medium-2", Difficulty.Medium, "...674.3....9..7.4.4.35189.2.916......4..86....6..3.28.....5.89.51...3..8..4..17."),
        new PuzzleInfo("medium-3", Difficulty.Medium, "..5.17..27.6...859....9....98.......3..18.6.5..7243.1...4.75....6.4...975....12.3"),
        new PuzzleInfo("medium-4", Difficulty.Medium, "..8.....1.2.9.....917.8..42.9..2..78.853.9..4.4...8.3.264.9..1....1.....1.3..6..7"),
        new PuzzleInfo("medium-5", Difficulty.Medium, "637.9........6....92.8.4..3..2..9..48.5632.9.......3.6..35......1..7.485..81..7.."),
        new PuzzleInfo("hard-1", Difficulty.Hard, "1....7.9..3..2...8..96..5....53..9...1..8...26....4...3......1..4......7..7...3.."),
        new PuzzleInfo("hard-2", Difficulty.Hard, ".1...5.8974....61...9.6.74.9.4.8..2...........3..16....7.6..4....3.....12...43.7."),
        new PuzzleInfo("hard-3", Difficulty.Hard, "..6....71...27...3...8.34..9.41...3.7....51.21...3.9.55......18.7.6.........9...."),
        new PuzzleInfo("hard-4", Difficulty.Hard, ".8.3.5..259...1..4..2...9..8.6.14..94.....2.....6.8....3.......6..8....5...5.94.."),
        new PuzzleInfo("hard-5", Difficulty.Hard, "...68..35.....2..84..3....7.2..9....3...1....6712..3.........46...8.1...5.3....8."),
    };

    /// <summary>
    /// Gets all built-in puzzles in the bank.
    /// </summary>
    public static IReadOnlyList<PuzzleInfo> All { get; } = Array.AsReadOnly(s_puzzles);

    /// <summary>
    /// Returns all puzzles matching the specified <paramref name="difficulty"/>.
    /// </summary>
    /// <param name="difficulty">The difficulty level to filter by.</param>
    /// <returns>An array of matching <see cref="PuzzleInfo"/> entries.</returns>
    public static PuzzleInfo[] GetByDifficulty(Difficulty difficulty)
    {
        List<PuzzleInfo> matches = new List<PuzzleInfo>();
        for (int i = 0; i < s_puzzles.Length; i++)
        {
            if (s_puzzles[i].Difficulty == difficulty)
            {
                matches.Add(s_puzzles[i]);
            }
        }

        return matches.ToArray();
    }

    /// <summary>
    /// Finds a puzzle by its unique identifier, or returns <see langword="null"/> if not found.
    /// </summary>
    /// <param name="id">The puzzle identifier (for example, <c>"easy-1"</c>).</param>
    /// <returns>The matching <see cref="PuzzleInfo"/>, or <see langword="null"/> when no puzzle matches <paramref name="id"/>.</returns>
    public static PuzzleInfo? FindById(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }

        for (int i = 0; i < s_puzzles.Length; i++)
        {
            if (string.Equals(s_puzzles[i].Id, id, StringComparison.Ordinal))
            {
                return s_puzzles[i];
            }
        }

        return null;
    }
}
