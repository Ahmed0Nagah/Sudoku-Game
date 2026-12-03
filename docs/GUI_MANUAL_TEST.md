# GUI Manual Test Checklist (`Sudoku.UI`)

Launch the application from the repository root with:

```bash
dotnet run --project src/Sudoku.UI
```

| # | Action | Expected Result |
| --- | --- | --- |
| 1 | Start the app and inspect the initial window. | Window opens with `Engine: Imperative`, `Difficulty: Easy`, `Puzzle: easy-1`, the 9x9 `easy-1` puzzle displayed (bold dark givens, empty cells blank), and status bar `Engine: Imperative \| Puzzle: easy-1 (40 givens) \| Hints: 0`. |
| 2 | Without selecting a cell, click digit button `5` (or `Erase`). | No cell changes; status bar appends `\| Select a cell first`. |
| 3 | Click an empty cell, then press Arrow keys (`Left`, `Right`, `Up`, `Down`) including up to/past board edges. | Clicked cell highlights in light blue; arrow keys move the highlight one cell at a time without moving focus to other buttons and clamp cleanly within rows `0..8` and columns `0..8` (if none was selected, pressing an arrow selects `(0, 0)`). |
| 4 | Select a given (bold dark) cell and press a digit `1`–`9` (or click a digit button / `Erase` / `Delete`). | The given digit does not change; no system beep; status bar appends `\| This cell is a given`. |
| 5 | Select an empty cell and type a valid digit (`1`–`9`, main row or NumPad) or click an on-screen digit button. | The digit appears centered in blue (user color); no system beep; status bar clears any previous temporary warning. |
| 6 | On that user-filled cell, test `Erase`, `Delete`, `Backspace`, `0` (`D0` and `NumPad0`). | Each clears the cell back to blank with no beep. |
| 7 | Ensure **Reject conflicting moves** is unchecked, select an empty cell, and enter a digit that duplicates another cell in the same row, column, or 3x3 box. | The digit is placed, and both conflicting digits turn red (user and given). |
| 8 | Clear or replace that conflicting digit with a non-conflicting digit. | The red conflict highlight disappears immediately from both cells. |
| 9 | Check **Reject conflicting moves**, select an empty cell, and try entering a conflicting digit; then try a non-conflicting digit. | The conflicting digit is rejected (`board` unchanged) and status bar appends `\| Move conflicts with the rules`; the non-conflicting digit succeeds. |
| 10 | Click **Hint** twice (even after placing a wrong digit elsewhere on the board). | Each click selects and fills the first empty cell in row-major order with the original puzzle's solution digit, and `Hints:` increments (`1`, then `2`). |
| 11 | Click **Solve**, then click **Hint** on the now-full board. | **Solve** fills the entire board with the solution, keeps `Hints:` unchanged, shows **no** congratulation popup, and appends `\| Solution shown by engine: Imperative`. Clicking **Hint** on the full board appends `\| Board is already full`. |
| 12 | Start a fresh game (`New Game`), click **Reset** and choose **No**; then click **Reset** and choose **Yes**. | Choosing **No** leaves the board, selection, and `Hints:` unchanged. Choosing **Yes** restores only the original givens, clears all user entries and selection, and resets `Hints: 0`. |
| 13 | Complete a puzzle manually (or via **Hint**) by entering the final missing valid digit into the last empty cell. | Status updates, and a `"Solved! Hints used: N"` message box appears once; entering/clearing and re-entering without Reset/New Game does not re-show the popup. |
| 14 | Switch **Difficulty** to `Medium`, pick a puzzle, click **New Game**; repeat for `Hard`. | Changing Difficulty refreshes the Puzzle dropdown list without resetting the active board; clicking **New Game** loads the selected puzzle, resets `Hints: 0`, clears selection, and re-arms win announcement. |
| 15 | Place a few user digits mid-game, then change the **Engine** dropdown (once multiple engines are registered). | The active engine switches and the current board (including user entries) is preserved without resetting the game. |
| 16 | Resize the window wider, taller, and down to its minimum size. | The 9x9 board remains square, scales smoothly without flicker, top controls stay visible, and the bottom digit/action panel wraps cleanly above the status bar without clipping. |
