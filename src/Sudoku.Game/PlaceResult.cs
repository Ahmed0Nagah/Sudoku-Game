namespace Sudoku.Game;

/// <summary>
/// Represents the outcome of attempting to place or clear a digit in a <see cref="GameSession"/>.
/// </summary>
public enum PlaceResult
{
    /// <summary>
    /// A digit from 1 to 9 was written to the cell.
    /// </summary>
    Placed,

    /// <summary>
    /// The cell was cleared by setting its value to 0.
    /// </summary>
    Cleared,

    /// <summary>
    /// The move was rejected because the target cell is one of the puzzle's original givens.
    /// </summary>
    RejectedGivenCell,

    /// <summary>
    /// The move was rejected because <see cref="GameSession.RejectConflictingMoves"/> is enabled
    /// and placing the digit violates Sudoku rules.
    /// </summary>
    RejectedRuleViolation,
}
