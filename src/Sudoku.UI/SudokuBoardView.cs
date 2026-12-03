using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using Sudoku.Contracts;

namespace Sudoku.UI;

/// <summary>
/// Event data for <see cref="SudokuBoardView.CellClicked"/>.
/// </summary>
public sealed class CellClickedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the zero-based row index (0 to 8) of the clicked cell.
    /// </summary>
    public int Row { get; }

    /// <summary>
    /// Gets the zero-based column index (0 to 8) of the clicked cell.
    /// </summary>
    public int Col { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CellClickedEventArgs"/> class.
    /// </summary>
    /// <param name="row">The zero-based row index (0 to 8).</param>
    /// <param name="col">The zero-based column index (0 to 8).</param>
    public CellClickedEventArgs(int row, int col)
    {
        Row = row;
        Col = col;
    }
}

/// <summary>
/// Event data for <see cref="SudokuBoardView.DigitEntered"/>.
/// </summary>
public sealed class DigitEnteredEventArgs : EventArgs
{
    /// <summary>
    /// Gets the entered digit (1 to 9).
    /// </summary>
    public int Digit { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DigitEnteredEventArgs"/> class.
    /// </summary>
    /// <param name="digit">The entered digit (1 to 9).</param>
    public DigitEnteredEventArgs(int digit)
    {
        Digit = digit;
    }
}

/// <summary>
/// Event data for <see cref="SudokuBoardView.MoveRequested"/>.
/// </summary>
public sealed class MoveRequestedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the requested row delta (-1, 0, or +1).
    /// </summary>
    public int RowDelta { get; }

    /// <summary>
    /// Gets the requested column delta (-1, 0, or +1).
    /// </summary>
    public int ColDelta { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MoveRequestedEventArgs"/> class.
    /// </summary>
    /// <param name="rowDelta">The row offset.</param>
    /// <param name="colDelta">The column offset.</param>
    public MoveRequestedEventArgs(int rowDelta, int colDelta)
    {
        RowDelta = rowDelta;
        ColDelta = colDelta;
    }
}

/// <summary>
/// Passive, double-buffered WinForms control that renders a 9x9 Sudoku grid
/// and raises <see cref="CellClicked"/> when the user clicks a cell.
/// </summary>
public sealed class SudokuBoardView : Control
{
    private const int GridSize = 9;
    private const int BoxSize = 3;
    private const int MaxDigit = 9;
    private const int OuterPadding = 8;

    private static readonly Color BoardBackgroundColor = Color.White;
    private static readonly Color SelectedCellColor = Color.FromArgb(219, 234, 254);
    private static readonly Color ThinLineColor = Color.FromArgb(190, 198, 210);
    private static readonly Color ThickLineColor = Color.FromArgb(30, 41, 59);
    private static readonly Color GivenDigitColor = Color.FromArgb(15, 23, 42);
    private static readonly Color UserDigitColor = Color.FromArgb(29, 78, 216);
    private static readonly Color ConflictDigitColor = Color.FromArgb(220, 38, 38);

    private int[,] _board = new int[GridSize, GridSize];
    private bool[,] _givens = new bool[GridSize, GridSize];
    private bool[,] _conflicts = new bool[GridSize, GridSize];
    private (int Row, int Col)? _selectedCell;

    /// <summary>
    /// Occurs when the user clicks a cell inside the 9x9 Sudoku board.
    /// </summary>
    public event EventHandler<CellClickedEventArgs>? CellClicked;

    /// <summary>
    /// Occurs when the user presses a digit key (1–9) while the board view has focus.
    /// </summary>
    public event EventHandler<DigitEnteredEventArgs>? DigitEntered;

    /// <summary>
    /// Occurs when the user requests clearing the selected cell via keyboard (0, Delete, or Backspace).
    /// </summary>
    public event EventHandler? ClearRequested;

    /// <summary>
    /// Occurs when the user presses an arrow key while the board view has focus.
    /// </summary>
    public event EventHandler<MoveRequestedEventArgs>? MoveRequested;

    /// <summary>
    /// Initializes a new instance of the <see cref="SudokuBoardView"/> control.
    /// </summary>
    public SudokuBoardView()
    {
        DoubleBuffered = true;
        SetStyle(
            ControlStyles.AllPaintingInWmPaint
            | ControlStyles.UserPaint
            | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw
            | ControlStyles.Selectable,
            true);
        TabStop = true;
        MinimumSize = new Size(360, 360);
        BackColor = SystemColors.Control;
    }

    /// <summary>
    /// Gets or sets the currently selected cell coordinate, or <see langword="null"/> if none is selected.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when setting a coordinate with <c>Row</c> or <c>Col</c> outside 0..8.
    /// </exception>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public (int Row, int Col)? SelectedCell
    {
        get
        {
            return _selectedCell;
        }
        set
        {
            if (value.HasValue)
            {
                if (value.Value.Row < 0 || value.Value.Row >= GridSize
                    || value.Value.Col < 0 || value.Value.Col >= GridSize)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        "Selected cell coordinates must be between 0 and 8.");
                }
            }

            _selectedCell = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Replaces the displayed board state, given-cell mask, and conflict highlights, then schedules a repaint.
    /// </summary>
    /// <param name="board">A 9x9 array of digits (0 = empty, 1–9 = placed digit).</param>
    /// <param name="givens">A 9x9 boolean mask identifying fixed puzzle givens.</param>
    /// <param name="conflicts">Positions of cells currently involved in conflicts.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="board"/>, <paramref name="givens"/>, or <paramref name="conflicts"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="board"/> or <paramref name="givens"/> is not 9x9, a board value is outside 0..9,
    /// or a conflict coordinate is outside 0..8.
    /// </exception>
    public void SetState(int[,] board, bool[,] givens, CellPosition[] conflicts)
    {
        ArgumentNullException.ThrowIfNull(board);
        ArgumentNullException.ThrowIfNull(givens);
        ArgumentNullException.ThrowIfNull(conflicts);

        if (board.GetLength(0) != GridSize || board.GetLength(1) != GridSize)
        {
            throw new ArgumentException("Board must be a 9x9 array.", nameof(board));
        }

        if (givens.GetLength(0) != GridSize || givens.GetLength(1) != GridSize)
        {
            throw new ArgumentException("Givens mask must be a 9x9 array.", nameof(givens));
        }

        int[,] boardCopy = new int[GridSize, GridSize];
        bool[,] givensCopy = new bool[GridSize, GridSize];
        for (int row = 0; row < GridSize; row++)
        {
            for (int col = 0; col < GridSize; col++)
            {
                int value = board[row, col];
                if (value < 0 || value > MaxDigit)
                {
                    throw new ArgumentException(
                        $"Board cell at ({row}, {col}) has invalid value {value}; expected 0..9.",
                        nameof(board));
                }

                boardCopy[row, col] = value;
                givensCopy[row, col] = givens[row, col];
            }
        }

        bool[,] conflictMask = new bool[GridSize, GridSize];
        for (int i = 0; i < conflicts.Length; i++)
        {
            CellPosition pos = conflicts[i];
            if (pos.Row < 0 || pos.Row >= GridSize || pos.Col < 0 || pos.Col >= GridSize)
            {
                throw new ArgumentException(
                    $"Conflict coordinate ({pos.Row}, {pos.Col}) is outside 0..8.",
                    nameof(conflicts));
            }

            conflictMask[pos.Row, pos.Col] = true;
        }

        _board = boardCopy;
        _givens = givensCopy;
        _conflicts = conflictMask;
        Invalidate();
    }

    /// <summary>
    /// Paints the square 9x9 grid, selection highlight, box dividers, and centered cell digits.
    /// </summary>
    /// <param name="e">Paint event arguments.</param>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        GetBoardBounds(out int left, out int top, out int cellSize, out int boardPixels);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.None;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using (SolidBrush backgroundBrush = new SolidBrush(BoardBackgroundColor))
        {
            g.FillRectangle(backgroundBrush, left, top, boardPixels, boardPixels);
        }

        if (_selectedCell.HasValue)
        {
            (int selRow, int selCol) = _selectedCell.Value;
            using (SolidBrush selectedBrush = new SolidBrush(SelectedCellColor))
            {
                g.FillRectangle(
                    selectedBrush,
                    left + selCol * cellSize,
                    top + selRow * cellSize,
                    cellSize,
                    cellSize);
            }
        }

        using (Pen thinPen = new Pen(ThinLineColor, 1f))
        {
            for (int i = 1; i < GridSize; i++)
            {
                if (i % BoxSize == 0)
                {
                    continue;
                }

                int x = left + i * cellSize;
                int y = top + i * cellSize;
                g.DrawLine(thinPen, x, top, x, top + boardPixels);
                g.DrawLine(thinPen, left, y, left + boardPixels, y);
            }
        }

        using (Pen thickPen = new Pen(ThickLineColor, 3f))
        {
            for (int i = 0; i <= GridSize; i += BoxSize)
            {
                int x = left + i * cellSize;
                int y = top + i * cellSize;
                g.DrawLine(thickPen, x, top, x, top + boardPixels);
                g.DrawLine(thickPen, left, y, left + boardPixels, y);
            }
        }

        float fontSize = Math.Max(10f, cellSize * 0.50f);
        using (Font givenFont = new Font(Font.FontFamily, fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
        using (Font userFont = new Font(Font.FontFamily, fontSize, FontStyle.Regular, GraphicsUnit.Pixel))
        using (SolidBrush givenBrush = new SolidBrush(GivenDigitColor))
        using (SolidBrush userBrush = new SolidBrush(UserDigitColor))
        using (SolidBrush conflictBrush = new SolidBrush(ConflictDigitColor))
        using (StringFormat format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;

            for (int row = 0; row < GridSize; row++)
            {
                for (int col = 0; col < GridSize; col++)
                {
                    int digit = _board[row, col];
                    if (digit == 0)
                    {
                        continue;
                    }

                    bool isGiven = _givens[row, col];
                    bool isConflict = _conflicts[row, col];

                    Font digitFont = isGiven ? givenFont : userFont;
                    Brush digitBrush = isConflict ? conflictBrush : (isGiven ? givenBrush : userBrush);

                    RectangleF cellRect = new RectangleF(
                        left + col * cellSize,
                        top + row * cellSize,
                        cellSize,
                        cellSize);

                    g.DrawString(digit.ToString(), digitFont, digitBrush, cellRect, format);
                }
            }
        }
    }

    /// <summary>
    /// Takes keyboard focus when clicked with the mouse.
    /// </summary>
    /// <param name="e">Mouse event arguments.</param>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
    }

    /// <summary>
    /// Marks arrow keys as input keys so they reach <see cref="OnKeyDown"/> instead of moving control focus.
    /// </summary>
    /// <param name="keyData">The key data to inspect.</param>
    /// <returns><see langword="true"/> for arrow keys; otherwise, the base result.</returns>
    protected override bool IsInputKey(Keys keyData)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.Up:
            case Keys.Down:
            case Keys.Left:
            case Keys.Right:
                return true;
            default:
                return base.IsInputKey(keyData);
        }
    }

    /// <summary>
    /// Translates digit, clear, and arrow keys into passive view events.
    /// </summary>
    /// <param name="e">Key event arguments.</param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Control || e.Alt)
        {
            return;
        }

        Keys key = e.KeyCode;
        if (key >= Keys.D1 && key <= Keys.D9)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            DigitEntered?.Invoke(this, new DigitEnteredEventArgs((int)(key - Keys.D0)));
            return;
        }

        if (key >= Keys.NumPad1 && key <= Keys.NumPad9)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            DigitEntered?.Invoke(this, new DigitEnteredEventArgs((int)(key - Keys.NumPad0)));
            return;
        }

        switch (key)
        {
            case Keys.Delete:
            case Keys.Back:
            case Keys.D0:
            case Keys.NumPad0:
                e.Handled = true;
                e.SuppressKeyPress = true;
                ClearRequested?.Invoke(this, EventArgs.Empty);
                return;
            case Keys.Up:
                e.Handled = true;
                e.SuppressKeyPress = true;
                MoveRequested?.Invoke(this, new MoveRequestedEventArgs(-1, 0));
                return;
            case Keys.Down:
                e.Handled = true;
                e.SuppressKeyPress = true;
                MoveRequested?.Invoke(this, new MoveRequestedEventArgs(1, 0));
                return;
            case Keys.Left:
                e.Handled = true;
                e.SuppressKeyPress = true;
                MoveRequested?.Invoke(this, new MoveRequestedEventArgs(0, -1));
                return;
            case Keys.Right:
                e.Handled = true;
                e.SuppressKeyPress = true;
                MoveRequested?.Invoke(this, new MoveRequestedEventArgs(0, 1));
                return;
        }
    }

    /// <summary>
    /// Raises <see cref="CellClicked"/> when the user clicks inside a cell on the board.
    /// </summary>
    /// <param name="e">Mouse event arguments.</param>
    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);

        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        GetBoardBounds(out int left, out int top, out int cellSize, out int boardPixels);
        if (e.X < left || e.X >= left + boardPixels || e.Y < top || e.Y >= top + boardPixels)
        {
            return;
        }

        int col = (e.X - left) / cellSize;
        int row = (e.Y - top) / cellSize;

        if (row >= 0 && row < GridSize && col >= 0 && col < GridSize)
        {
            CellClicked?.Invoke(this, new CellClickedEventArgs(row, col));
        }
    }

    private void GetBoardBounds(out int left, out int top, out int cellSize, out int boardPixels)
    {
        int available = Math.Max(GridSize, Math.Min(ClientSize.Width, ClientSize.Height) - (OuterPadding * 2));
        cellSize = Math.Max(1, available / GridSize);
        boardPixels = cellSize * GridSize;
        left = (ClientSize.Width - boardPixels) / 2;
        top = (ClientSize.Height - boardPixels) / 2;
    }
}
