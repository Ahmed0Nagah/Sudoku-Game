using System;
using Sudoku.Contracts;

namespace Sudoku.Game;

/// <summary>
/// Manages mutable Sudoku gameplay state on top of a swappable <see cref="ISudokuEngine"/>.
/// </summary>
public sealed class GameSession
{
    private const int BoardSize = 9;
    private const int MaxDigit = 9;

    private ISudokuEngine _engine;
    private PuzzleInfo? _currentPuzzle;
    private int[,]? _board;
    private bool[,]? _givens;
    private SolveResult? _cachedSolution;
    private int _hintsUsed;

    /// <summary>
    /// Initializes a new <see cref="GameSession"/> using the specified Sudoku engine.
    /// </summary>
    /// <param name="engine">The <see cref="ISudokuEngine"/> used for validation, conflict checks, and solving.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="engine"/> is <see langword="null"/>.</exception>
    public GameSession(ISudokuEngine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);
        _engine = engine;
    }

    /// <summary>
    /// Gets or sets the <see cref="ISudokuEngine"/> used by this session.
    /// Replacing the engine discards any cached puzzle solution while preserving the current board.
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when setting the property to <see langword="null"/>.</exception>
    public ISudokuEngine Engine
    {
        get
        {
            return _engine;
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _engine = value;
            _cachedSolution = null;
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether <see cref="TryPlace"/> rejects non-zero digits
    /// that create a row, column, or box conflict. Defaults to <see langword="false"/>.
    /// </summary>
    public bool RejectConflictingMoves { get; set; }

    /// <summary>
    /// Gets a value indicating whether a game has been started.
    /// </summary>
    public bool HasGame
    {
        get
        {
            return _currentPuzzle is not null;
        }
    }

    /// <summary>
    /// Gets the active <see cref="PuzzleInfo"/>, or <see langword="null"/> if no game has been started.
    /// </summary>
    public PuzzleInfo? CurrentPuzzle
    {
        get
        {
            return _currentPuzzle;
        }
    }

    /// <summary>
    /// Gets the number of hints applied during the current game (reset to 0 by <see cref="StartNewGame"/> and <see cref="Reset"/>).
    /// </summary>
    public int HintsUsed
    {
        get
        {
            return _hintsUsed;
        }
    }

    /// <summary>
    /// Starts a new game from <paramref name="puzzle"/>, marking its non-zero cells as fixed givens,
    /// resetting <see cref="HintsUsed"/> to 0, and clearing any cached solution.
    /// </summary>
    /// <param name="puzzle">The puzzle to load.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="puzzle"/> is <see langword="null"/>.</exception>
    public void StartNewGame(PuzzleInfo puzzle)
    {
        ArgumentNullException.ThrowIfNull(puzzle);

        int[,] board = puzzle.CreateBoard();
        bool[,] givens = new bool[BoardSize, BoardSize];

        for (int row = 0; row < BoardSize; row++)
        {
            for (int col = 0; col < BoardSize; col++)
            {
                if (board[row, col] != 0)
                {
                    givens[row, col] = true;
                }
            }
        }

        _currentPuzzle = puzzle;
        _board = board;
        _givens = givens;
        _hintsUsed = 0;
        _cachedSolution = null;
    }

    /// <summary>
    /// Gets the current digit at (<paramref name="row"/>, <paramref name="col"/>), where 0 denotes an empty cell.
    /// </summary>
    /// <param name="row">Zero-based row index (0 to 8).</param>
    /// <param name="col">Zero-based column index (0 to 8).</param>
    /// <returns>The cell value (0 to 9).</returns>
    /// <exception cref="InvalidOperationException">Thrown when no game is active.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="row"/> or <paramref name="col"/> is outside 0..8.</exception>
    public int GetCell(int row, int col)
    {
        EnsureActiveGame();
        ValidatePosition(row, col);

        return _board![row, col];
    }

    /// <summary>
    /// Determines whether the cell at (<paramref name="row"/>, <paramref name="col"/>) is one of the puzzle's original givens.
    /// </summary>
    /// <param name="row">Zero-based row index (0 to 8).</param>
    /// <param name="col">Zero-based column index (0 to 8).</param>
    /// <returns><see langword="true"/> if the cell is a fixed given; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no game is active.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="row"/> or <paramref name="col"/> is outside 0..8.</exception>
    public bool IsGiven(int row, int col)
    {
        EnsureActiveGame();
        ValidatePosition(row, col);

        return _givens![row, col];
    }

    /// <summary>
    /// Returns a fresh 9x9 copy of the current board state.
    /// </summary>
    /// <returns>A newly allocated 9x9 <c>int[,]</c> array.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no game is active.</exception>
    public int[,] GetBoardSnapshot()
    {
        EnsureActiveGame();
        return CopyBoard(_board!);
    }

    /// <summary>
    /// Attempts to place <paramref name="value"/> (1–9) or clear (0) the cell at (<paramref name="row"/>, <paramref name="col"/>).
    /// </summary>
    /// <param name="row">Zero-based row index (0 to 8).</param>
    /// <param name="col">Zero-based column index (0 to 8).</param>
    /// <param name="value">Digit to place (1 to 9), or 0 to clear the cell.</param>
    /// <returns>A <see cref="PlaceResult"/> describing whether the move was accepted or why it was rejected.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no game is active.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="row"/> or <paramref name="col"/> is outside 0..8, or <paramref name="value"/> is outside 0..9.
    /// </exception>
    public PlaceResult TryPlace(int row, int col, int value)
    {
        EnsureActiveGame();
        ValidatePosition(row, col);
        ValidateValue(value);

        if (_givens![row, col])
        {
            return PlaceResult.RejectedGivenCell;
        }

        if (value == 0)
        {
            _board![row, col] = 0;
            return PlaceResult.Cleared;
        }

        if (RejectConflictingMoves)
        {
            int[,] snapshot = CopyBoard(_board!);
            if (!_engine.IsValidMove(snapshot, row, col, value))
            {
                return PlaceResult.RejectedRuleViolation;
            }
        }

        _board![row, col] = value;
        return PlaceResult.Placed;
    }

    /// <summary>
    /// Returns all currently conflicting non-empty cells as reported by the active <see cref="Engine"/>.
    /// </summary>
    /// <returns>An array of conflicting <see cref="CellPosition"/> values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no game is active.</exception>
    public CellPosition[] GetConflicts()
    {
        EnsureActiveGame();
        return _engine.GetConflicts(CopyBoard(_board!));
    }

    /// <summary>
    /// Determines whether the current board is completely filled and valid according to the active <see cref="Engine"/>.
    /// </summary>
    /// <returns><see langword="true"/> if the board is complete and valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no game is active.</exception>
    public bool IsSolved()
    {
        EnsureActiveGame();
        return _engine.IsComplete(CopyBoard(_board!));
    }

    /// <summary>
    /// Restores the board to the current puzzle's original givens and resets <see cref="HintsUsed"/> to 0,
    /// keeping the game active and preserving any cached solution.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when no game is active.</exception>
    public void Reset()
    {
        EnsureActiveGame();

        _board = _currentPuzzle!.CreateBoard();
        _hintsUsed = 0;
    }

    /// <summary>
    /// Fills the first empty cell in row-major order using the solution of the original puzzle
    /// and increments <see cref="HintsUsed"/>, or returns <see langword="null"/> if the board has no empty cells.
    /// </summary>
    /// <returns>
    /// The applied <see cref="Hint"/>, or <see langword="null"/> when the board is already completely filled.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no game is active or when the engine reports that the puzzle has no solution.
    /// </exception>
    public Hint? ApplyHint()
    {
        EnsureActiveGame();

        int targetRow = -1;
        int targetCol = -1;
        for (int row = 0; row < BoardSize; row++)
        {
            for (int col = 0; col < BoardSize; col++)
            {
                if (_board![row, col] == 0)
                {
                    targetRow = row;
                    targetCol = col;
                    break;
                }
            }

            if (targetRow >= 0)
            {
                break;
            }
        }

        if (targetRow < 0)
        {
            return null;
        }

        int[,] solution = GetOrComputeSolutionBoard();
        int value = solution[targetRow, targetCol];
        _board![targetRow, targetCol] = value;
        _hintsUsed++;

        return new Hint(targetRow, targetCol, value);
    }

    /// <summary>
    /// Fills all non-given cells with the cached solution of the original puzzle without modifying <see cref="HintsUsed"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no game is active or when the engine reports that the puzzle has no solution.
    /// </exception>
    public void ShowSolution()
    {
        EnsureActiveGame();

        int[,] solution = GetOrComputeSolutionBoard();
        for (int row = 0; row < BoardSize; row++)
        {
            for (int col = 0; col < BoardSize; col++)
            {
                if (!_givens![row, col])
                {
                    _board![row, col] = solution[row, col];
                }
            }
        }
    }

    private void EnsureActiveGame()
    {
        if (_board is null || _givens is null || _currentPuzzle is null)
        {
            throw new InvalidOperationException("No active game has been started.");
        }
    }

    private int[,] GetOrComputeSolutionBoard()
    {
        if (_cachedSolution is null)
        {
            int[,] originalBoard = _currentPuzzle!.CreateBoard();
            _cachedSolution = _engine.Solve(originalBoard);
        }

        if (!_cachedSolution.Solved)
        {
            throw new InvalidOperationException("The puzzle has no solution.");
        }

        return _cachedSolution.Board;
    }

    private static void ValidatePosition(int row, int col)
    {
        if (row < 0 || row >= BoardSize)
        {
            throw new ArgumentOutOfRangeException(nameof(row), row, "Row index must be between 0 and 8.");
        }

        if (col < 0 || col >= BoardSize)
        {
            throw new ArgumentOutOfRangeException(nameof(col), col, "Column index must be between 0 and 8.");
        }
    }

    private static void ValidateValue(int value)
    {
        if (value < 0 || value > MaxDigit)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Cell value must be between 0 and 9.");
        }
    }

    private static int[,] CopyBoard(int[,] source)
    {
        int[,] copy = new int[BoardSize, BoardSize];
        for (int row = 0; row < BoardSize; row++)
        {
            for (int col = 0; col < BoardSize; col++)
            {
                copy[row, col] = source[row, col];
            }
        }

        return copy;
    }
}
