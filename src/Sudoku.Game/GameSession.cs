using System;
using Sudoku.Contracts;

namespace Sudoku.Game;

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

    public GameSession(ISudokuEngine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);
        _engine = engine;
    }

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

    public bool RejectConflictingMoves { get; set; }

    public bool HasGame
    {
        get
        {
            return _currentPuzzle is not null;
        }
    }

    public PuzzleInfo? CurrentPuzzle
    {
        get
        {
            return _currentPuzzle;
        }
    }

    public int HintsUsed
    {
        get
        {
            return _hintsUsed;
        }
    }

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

    public int GetCell(int row, int col)
    {
        EnsureActiveGame();
        ValidatePosition(row, col);

        return _board![row, col];
    }

    public bool IsGiven(int row, int col)
    {
        EnsureActiveGame();
        ValidatePosition(row, col);

        return _givens![row, col];
    }

    public int[,] GetBoardSnapshot()
    {
        EnsureActiveGame();
        return CopyBoard(_board!);
    }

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

    public CellPosition[] GetConflicts()
    {
        EnsureActiveGame();
        return _engine.GetConflicts(CopyBoard(_board!));
    }

    public bool IsSolved()
    {
        EnsureActiveGame();
        return _engine.IsComplete(CopyBoard(_board!));
    }

    public void Reset()
    {
        EnsureActiveGame();

        _board = _currentPuzzle!.CreateBoard();
        _hintsUsed = 0;
    }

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
