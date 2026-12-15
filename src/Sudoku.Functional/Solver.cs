using System.Collections.Immutable;
using System.Linq;
using Sudoku.Contracts;

namespace Sudoku.Functional;

internal static class Solver
{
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
