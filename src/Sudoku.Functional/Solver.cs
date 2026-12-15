using System.Collections.Immutable;
using System.Linq;
using Sudoku.Contracts;

namespace Sudoku.Functional;

/// <summary>
/// Pure recursive functional Sudoku solver using Minimum Remaining Values (MRV) candidate ordering.
/// </summary>
internal static class Solver
{
    /// <summary>
    /// Recursively searches for a valid completion of <paramref name="board"/> without mutating state.
    /// Returns the solved <see cref="ImmutableBoard"/>, or <see langword="null"/> if unsolvable.
    /// </summary>
    internal static ImmutableBoard? Solve(ImmutableBoard board)
    {
        var nextEmpty = ImmutableBoard.AllPositions
            .Where(pos => board.Get(pos) == 0)
            .Select(pos => (Pos: pos, Candidates: SudokuRules.Candidates(board, pos)))
            .OrderBy(entry => entry.Candidates.Length)
            .Cast<(CellPosition Pos, ImmutableArray<int> Candidates)?>()
            .FirstOrDefault();

        return nextEmpty switch
        {
            null => board,
            { Candidates.IsEmpty: true } => null,
            var (pos, candidates) => candidates
                .Select(digit => Solve(board.WithCell(pos, digit)))
                .FirstOrDefault(solution => solution is not null),
        };
    }
}
