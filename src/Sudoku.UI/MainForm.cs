using System;
using System.Drawing;
using System.Windows.Forms;
using Sudoku.Contracts;
using Sudoku.Game;

namespace Sudoku.UI;

/// <summary>
/// Main application window hosting the engine/puzzle selectors, Sudoku board view, and status bar.
/// </summary>
public sealed class MainForm : Form
{
    private const int GridSize = 9;

    private readonly GameSession _session;
    private readonly ComboBox _engineComboBox;
    private readonly ComboBox _difficultyComboBox;
    private readonly ComboBox _puzzleComboBox;
    private readonly Button _newGameButton;
    private readonly SudokuBoardView _boardView;
    private readonly ToolStripStatusLabel _statusLabel;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainForm"/> class and starts the default Easy game.
    /// </summary>
    public MainForm()
    {
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Sudoku";
        MinimumSize = new Size(580, 560);
        Size = new Size(660, 680);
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

        topBar.Controls.Add(CreateTopBarLabel("Engine:"));
        topBar.Controls.Add(_engineComboBox);
        topBar.Controls.Add(CreateTopBarLabel("Difficulty:"));
        topBar.Controls.Add(_difficultyComboBox);
        topBar.Controls.Add(CreateTopBarLabel("Puzzle:"));
        topBar.Controls.Add(_puzzleComboBox);
        topBar.Controls.Add(_newGameButton);

        _boardView = new SudokuBoardView
        {
            Dock = DockStyle.Fill,
        };

        _statusLabel = new ToolStripStatusLabel();
        StatusStrip statusStrip = new StatusStrip
        {
            Dock = DockStyle.Bottom,
        };
        statusStrip.Items.Add(_statusLabel);

        // Add Fill control first so Top and Bottom docked bars reserve edges cleanly.
        Controls.Add(_boardView);
        Controls.Add(topBar);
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

        _engineComboBox.SelectedIndexChanged += OnEngineSelectedIndexChanged;
        _difficultyComboBox.SelectedIndexChanged += OnDifficultySelectedIndexChanged;
        _newGameButton.Click += OnNewGameClick;
        _boardView.CellClicked += OnBoardCellClicked;

        RefreshBoard();
    }

    private static Label CreateTopBarLabel(string text)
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
        RefreshBoard();
    }

    private void OnBoardCellClicked(object? sender, CellClickedEventArgs e)
    {
        _boardView.SelectedCell = (e.Row, e.Col);
    }

    private void RefreshBoard()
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

        CellPosition[] conflicts = _session.GetConflicts();
        _boardView.SetState(snapshot, givens, conflicts);

        PuzzleInfo? puzzle = _session.CurrentPuzzle;
        string puzzleText = puzzle is not null
            ? $"{puzzle.Id} ({puzzle.GivenCount} givens)"
            : "None";

        _statusLabel.Text =
            $"Engine: {GetSelectedEngineName()} | Puzzle: {puzzleText} | Hints: {_session.HintsUsed}";
    }
}
