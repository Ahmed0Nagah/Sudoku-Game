using System;
using System.Drawing;
using System.Windows.Forms;
using Sudoku.Contracts;
using Sudoku.Game;

namespace Sudoku.UI;

/// <summary>
/// Main application window hosting the engine/puzzle selectors, Sudoku board view,
/// digit/action controls, and status bar.
/// </summary>
public sealed class MainForm : Form
{
    private const int GridSize = 9;
    private const int MaxDigit = 9;

    private readonly GameSession _session;
    private readonly ComboBox _engineComboBox;
    private readonly ComboBox _difficultyComboBox;
    private readonly ComboBox _puzzleComboBox;
    private readonly Button _newGameButton;
    private readonly SudokuBoardView _boardView;
    private readonly CheckBox _rejectConflictsCheckBox;
    private readonly ToolStripStatusLabel _statusLabel;

    private bool _winAnnounced;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainForm"/> class and starts the default Easy game.
    /// </summary>
    public MainForm()
    {
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Sudoku";
        MinimumSize = new Size(580, 640);
        Size = new Size(680, 760);
        StartPosition = FormStartPosition.CenterScreen;

        _engineComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 115,
            Margin = new Padding(4, 3, 12, 3),
        };
        _difficultyComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 95,
            Margin = new Padding(4, 3, 12, 3),
        };
        _puzzleComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 105,
            Margin = new Padding(4, 3, 12, 3),
        };
        _newGameButton = new Button
        {
            Text = "New Game",
            AutoSize = true,
            Margin = new Padding(4, 2, 4, 2),
        };

        FlowLayoutPanel topBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Padding = new Padding(10, 8, 10, 8),
        };

        topBar.Controls.Add(CreateLabel("Engine:"));
        topBar.Controls.Add(_engineComboBox);
        topBar.Controls.Add(CreateLabel("Difficulty:"));
        topBar.Controls.Add(_difficultyComboBox);
        topBar.Controls.Add(CreateLabel("Puzzle:"));
        topBar.Controls.Add(_puzzleComboBox);
        topBar.Controls.Add(_newGameButton);

        _boardView = new SudokuBoardView
        {
            Dock = DockStyle.Fill,
        };

        FlowLayoutPanel bottomPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(10, 6, 10, 8),
        };

        for (int digit = 1; digit <= MaxDigit; digit++)
        {
            int digitToPlace = digit;
            Button digitButton = new Button
            {
                Text = digit.ToString(),
                Size = new Size(34, 30),
                Margin = new Padding(2),
            };
            digitButton.Click += (sender, args) =>
            {
                PlaceOrClearSelectedCell(digitToPlace);
                _boardView.Focus();
            };
            bottomPanel.Controls.Add(digitButton);
        }

        Button eraseButton = new Button
        {
            Text = "Erase",
            AutoSize = true,
            Height = 30,
            Margin = new Padding(4, 2, 12, 2),
        };
        eraseButton.Click += (sender, args) =>
        {
            PlaceOrClearSelectedCell(0);
            _boardView.Focus();
        };
        bottomPanel.Controls.Add(eraseButton);

        Button resetButton = new Button
        {
            Text = "Reset",
            AutoSize = true,
            Height = 30,
            Margin = new Padding(2),
        };
        resetButton.Click += OnResetClick;
        bottomPanel.Controls.Add(resetButton);

        Button hintButton = new Button
        {
            Text = "Hint",
            AutoSize = true,
            Height = 30,
            Margin = new Padding(2),
        };
        hintButton.Click += OnHintClick;
        bottomPanel.Controls.Add(hintButton);

        Button solveButton = new Button
        {
            Text = "Solve",
            AutoSize = true,
            Height = 30,
            Margin = new Padding(2, 2, 12, 2),
        };
        solveButton.Click += OnSolveClick;
        bottomPanel.Controls.Add(solveButton);

        _rejectConflictsCheckBox = new CheckBox
        {
            Text = "Reject conflicting moves",
            AutoSize = true,
            Checked = false,
            Margin = new Padding(4, 7, 4, 2),
        };
        _rejectConflictsCheckBox.CheckedChanged += OnRejectConflictsCheckedChanged;
        bottomPanel.Controls.Add(_rejectConflictsCheckBox);

        _statusLabel = new ToolStripStatusLabel();
        StatusStrip statusStrip = new StatusStrip
        {
            Dock = DockStyle.Bottom,
        };
        statusStrip.Items.Add(_statusLabel);

        // Add Fill first, then Top and Bottom bars (StatusStrip last so it claims the bottommost edge).
        Controls.Add(_boardView);
        Controls.Add(topBar);
        Controls.Add(bottomPanel);
        Controls.Add(statusStrip);

        _engineComboBox.Items.AddRange(EngineCatalog.Names);
        _engineComboBox.SelectedItem = "Imperative";

        _difficultyComboBox.Items.Add(Difficulty.Easy);
        _difficultyComboBox.Items.Add(Difficulty.Medium);
        _difficultyComboBox.Items.Add(Difficulty.Hard);
        _difficultyComboBox.SelectedItem = Difficulty.Easy;

        PopulatePuzzleComboBox(Difficulty.Easy, "easy-1");

        string initialEngineName = GetSelectedEngineName();
        _session = new GameSession(EngineCatalog.Create(initialEngineName));
        PuzzleInfo initialPuzzle = PuzzleBank.FindById("easy-1") ?? PuzzleBank.GetByDifficulty(Difficulty.Easy)[0];
        _session.StartNewGame(initialPuzzle);
        _winAnnounced = false;

        _engineComboBox.SelectedIndexChanged += OnEngineSelectedIndexChanged;
        _difficultyComboBox.SelectedIndexChanged += OnDifficultySelectedIndexChanged;
        _newGameButton.Click += OnNewGameClick;
        _boardView.CellClicked += OnBoardCellClicked;
        _boardView.DigitEntered += OnBoardDigitEntered;
        _boardView.ClearRequested += OnBoardClearRequested;
        _boardView.MoveRequested += OnBoardMoveRequested;

        RefreshBoard();
    }

    private static Label CreateLabel(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 6, 2, 3),
        };
    }

    private void PopulatePuzzleComboBox(Difficulty difficulty, string? preferredPuzzleId)
    {
        PuzzleInfo[] puzzles = PuzzleBank.GetByDifficulty(difficulty);
        _puzzleComboBox.BeginUpdate();
        try
        {
            _puzzleComboBox.Items.Clear();
            for (int i = 0; i < puzzles.Length; i++)
            {
                _puzzleComboBox.Items.Add(puzzles[i].Id);
            }

            if (preferredPuzzleId is not null && _puzzleComboBox.Items.Contains(preferredPuzzleId))
            {
                _puzzleComboBox.SelectedItem = preferredPuzzleId;
            }
            else if (_puzzleComboBox.Items.Count > 0)
            {
                _puzzleComboBox.SelectedIndex = 0;
            }
        }
        finally
        {
            _puzzleComboBox.EndUpdate();
        }
    }

    private string GetSelectedEngineName()
    {
        return _engineComboBox.SelectedItem as string ?? EngineCatalog.Names[0];
    }

    private void OnEngineSelectedIndexChanged(object? sender, EventArgs e)
    {
        string engineName = GetSelectedEngineName();
        _session.Engine = EngineCatalog.Create(engineName);
        RefreshBoard();
    }

    private void OnDifficultySelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_difficultyComboBox.SelectedItem is Difficulty difficulty)
        {
            PopulatePuzzleComboBox(difficulty, null);
        }
    }

    private void OnNewGameClick(object? sender, EventArgs e)
    {
        if (_puzzleComboBox.SelectedItem is not string puzzleId)
        {
            return;
        }

        PuzzleInfo? puzzle = PuzzleBank.FindById(puzzleId);
        if (puzzle is null)
        {
            return;
        }

        _session.StartNewGame(puzzle);
        _boardView.SelectedCell = null;
        _winAnnounced = false;
        RefreshBoard();
        _boardView.Focus();
    }

    private void OnRejectConflictsCheckedChanged(object? sender, EventArgs e)
    {
        _session.RejectConflictingMoves = _rejectConflictsCheckBox.Checked;
        _boardView.Focus();
    }

    private void OnResetClick(object? sender, EventArgs e)
    {
        DialogResult confirmation = MessageBox.Show(
            this,
            "Reset the board to the puzzle's original givens?",
            "Confirm Reset",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        _session.Reset();
        _boardView.SelectedCell = null;
        _winAnnounced = false;
        RefreshBoard();
        _boardView.Focus();
    }

    private void OnHintClick(object? sender, EventArgs e)
    {
        if (!TryEngineCall(() => _session.ApplyHint(), out Hint? hint))
        {
            return;
        }

        if (!hint.HasValue)
        {
            UpdateStatus("Board is already full");
            return;
        }

        _boardView.SelectedCell = (hint.Value.Row, hint.Value.Col);
        RefreshBoard();
        CheckWinAfterUserOrHintMove();
        _boardView.Focus();
    }

    private void OnSolveClick(object? sender, EventArgs e)
    {
        if (!TryEngineAction(() => _session.ShowSolution()))
        {
            return;
        }

        RefreshBoard($"Solution shown by engine: {GetSelectedEngineName()}");
        _boardView.Focus();
    }

    private void OnBoardCellClicked(object? sender, CellClickedEventArgs e)
    {
        _boardView.SelectedCell = (e.Row, e.Col);
    }

    private void OnBoardDigitEntered(object? sender, DigitEnteredEventArgs e)
    {
        PlaceOrClearSelectedCell(e.Digit);
    }

    private void OnBoardClearRequested(object? sender, EventArgs e)
    {
        PlaceOrClearSelectedCell(0);
    }

    private void OnBoardMoveRequested(object? sender, MoveRequestedEventArgs e)
    {
        if (!_boardView.SelectedCell.HasValue)
        {
            _boardView.SelectedCell = (0, 0);
            return;
        }

        (int row, int col) = _boardView.SelectedCell.Value;
        int nextRow = Math.Clamp(row + e.RowDelta, 0, GridSize - 1);
        int nextCol = Math.Clamp(col + e.ColDelta, 0, GridSize - 1);
        _boardView.SelectedCell = (nextRow, nextCol);
    }

    private void PlaceOrClearSelectedCell(int value)
    {
        if (!_boardView.SelectedCell.HasValue)
        {
            UpdateStatus("Select a cell first");
            return;
        }

        (int row, int col) = _boardView.SelectedCell.Value;
        if (!TryEngineCall(() => _session.TryPlace(row, col, value), out PlaceResult result))
        {
            return;
        }

        switch (result)
        {
            case PlaceResult.Placed:
            case PlaceResult.Cleared:
                RefreshBoard();
                CheckWinAfterUserOrHintMove();
                break;
            case PlaceResult.RejectedGivenCell:
                UpdateStatus("This cell is a given");
                break;
            case PlaceResult.RejectedRuleViolation:
                UpdateStatus("Move conflicts with the rules");
                break;
        }
    }

    private void CheckWinAfterUserOrHintMove()
    {
        if (_winAnnounced)
        {
            return;
        }

        if (!TryEngineCall(() => _session.IsSolved(), out bool solved))
        {
            return;
        }

        if (solved)
        {
            _winAnnounced = true;
            MessageBox.Show(
                this,
                $"Solved! Hints used: {_session.HintsUsed}",
                "Sudoku Solved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    private void RefreshBoard(string? statusMessage = null)
    {
        int[,] snapshot = _session.GetBoardSnapshot();
        bool[,] givens = new bool[GridSize, GridSize];
        for (int row = 0; row < GridSize; row++)
        {
            for (int col = 0; col < GridSize; col++)
            {
                givens[row, col] = _session.IsGiven(row, col);
            }
        }

        CellPosition[] conflicts;
        string? effectiveStatus = statusMessage;
        try
        {
            conflicts = _session.GetConflicts();
        }
        catch (Exception ex)
        {
            conflicts = Array.Empty<CellPosition>();
            effectiveStatus = ReportEngineError(ex);
        }

        _boardView.SetState(snapshot, givens, conflicts);
        UpdateStatus(effectiveStatus);
    }

    private void UpdateStatus(string? temporaryMessage = null)
    {
        PuzzleInfo? puzzle = _session.CurrentPuzzle;
        string puzzleText = puzzle is not null
            ? $"{puzzle.Id} ({puzzle.GivenCount} givens)"
            : "None";

        string baseStatus =
            $"Engine: {GetSelectedEngineName()} | Puzzle: {puzzleText} | Hints: {_session.HintsUsed}";

        _statusLabel.Text = string.IsNullOrEmpty(temporaryMessage)
            ? baseStatus
            : $"{baseStatus} | {temporaryMessage}";
    }

    private bool TryEngineCall<T>(Func<T> call, out T result)
    {
        try
        {
            result = call();
            return true;
        }
        catch (Exception ex)
        {
            ReportEngineError(ex);
            result = default!;
            return false;
        }
    }

    private bool TryEngineAction(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception ex)
        {
            ReportEngineError(ex);
            return false;
        }
    }

    private string ReportEngineError(Exception ex)
    {
        string engineName = GetSelectedEngineName();
        string errorMessage = $"Engine '{engineName}' error: {ex.Message}";
        UpdateStatus(errorMessage);
        MessageBox.Show(
            this,
            errorMessage,
            "Engine error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
        return errorMessage;
    }
}
