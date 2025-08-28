using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace SudokuGameUA
{
    public class SudokuForm : Form
    {
        private SudokuGame _game = new SudokuGame();
        private TextBox[,] _cells = new TextBox[9, 9];
        private Button[,] _noteCells = new Button[9, 9];
        private bool _notesMode = false;
        private Tuple<int, int> _selectedCell = null;

        private Label _lblTime;
        private Label _lblErrors;
        private Label _lblDifficulty;
        private Button _btnNewGame;
        private Button _btnNotes;
        private Button _btnUndo;
        private Button _btnClear;
        private Button _btnHint;
        private Button _btnSolve;
        private Button _btnCheck;
        private Timer _gameTimer;

        public SudokuForm()
        {
            InitializeComponent();
            CreateBoard();
            NewGame(Difficulty.Easy);
            UpdateUI();
        }

        private void InitializeComponent()
        {
            this.Text = "Гра Судоку";
            this.ClientSize = new Size(700, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "Судоку";
            lblTitle.Font = new Font("Arial", 24, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);
            this.Controls.Add(lblTitle);

            // Информационные метки
            _lblTime = new Label();
            _lblTime.Location = new Point(500, 80);
            _lblTime.AutoSize = true;
            _lblTime.Font = new Font("Arial", 10);
            this.Controls.Add(_lblTime);

            _lblErrors = new Label();
            _lblErrors.Location = new Point(500, 110);
            _lblErrors.AutoSize = true;
            _lblErrors.Font = new Font("Arial", 10);
            this.Controls.Add(_lblErrors);

            _lblDifficulty = new Label();
            _lblDifficulty.Location = new Point(500, 140);
            _lblDifficulty.AutoSize = true;
            _lblDifficulty.Font = new Font("Arial", 10);
            this.Controls.Add(_lblDifficulty);

            // Кнопки управления
            _btnNewGame = new Button();
            _btnNewGame.Text = "Нова гра";
            _btnNewGame.Location = new Point(500, 180);
            _btnNewGame.Size = new Size(150, 30);
            _btnNewGame.Click += BtnNewGame_Click;
            this.Controls.Add(_btnNewGame);

            _btnNotes = new Button();
            _btnNotes.Text = "Нотатки (N)";
            _btnNotes.Location = new Point(500, 220);
            _btnNotes.Size = new Size(150, 30);
            _btnNotes.Click += BtnNotes_Click;
            this.Controls.Add(_btnNotes);

            _btnUndo = new Button();
            _btnUndo.Text = "Скасувати (Ctrl+Z)";
            _btnUndo.Location = new Point(500, 260);
            _btnUndo.Size = new Size(150, 30);
            _btnUndo.Click += BtnUndo_Click;
            this.Controls.Add(_btnUndo);

            _btnClear = new Button();
            _btnClear.Text = "Очистити (Del)";
            _btnClear.Location = new Point(500, 300);
            _btnClear.Size = new Size(150, 30);
            _btnClear.Click += BtnClear_Click;
            this.Controls.Add(_btnClear);

            _btnHint = new Button();
            _btnHint.Text = "Підказка (H)";
            _btnHint.Location = new Point(500, 340);
            _btnHint.Size = new Size(150, 30);
            _btnHint.Click += BtnHint_Click;
            this.Controls.Add(_btnHint);

            _btnCheck = new Button();
            _btnCheck.Text = "Перевірити (C)";
            _btnCheck.Location = new Point(500, 380);
            _btnCheck.Size = new Size(150, 30);
            _btnCheck.Click += BtnCheck_Click;
            this.Controls.Add(_btnCheck);

            _btnSolve = new Button();
            _btnSolve.Text = "Розв'язок (S)";
            _btnSolve.Location = new Point(500, 420);
            _btnSolve.Size = new Size(150, 30);
            _btnSolve.Click += BtnSolve_Click;
            this.Controls.Add(_btnSolve);

            // Панель с цифрами для выбора
            Panel numberPanel = new Panel();
            numberPanel.Location = new Point(500, 460);
            numberPanel.Size = new Size(150, 150);
            this.Controls.Add(numberPanel);

            // Кнопки с цифрами
            for (int i = 0; i < 9; i++)
            {
                Button numBtn = new Button();
                numBtn.Text = (i + 1).ToString();
                numBtn.Size = new Size(40, 40);
                numBtn.Location = new Point((i % 3) * 50, (i / 3) * 50);
                numBtn.Font = new Font("Arial", 14);
                numBtn.Click += NumberButton_Click;
                numberPanel.Controls.Add(numBtn);
            }

            // Таймер для обновления времени
            _gameTimer = new Timer();
            _gameTimer.Interval = 1000;
            _gameTimer.Tick += GameTimer_Tick;
            _gameTimer.Start();

            // Настройка горячих клавиш
            this.KeyPreview = true;
            this.KeyDown += SudokuForm_KeyDown;
        }

        private void CreateBoard()
        {
            Panel boardPanel = new Panel();
            boardPanel.Size = new Size(450, 450);
            boardPanel.Location = new Point(20, 80);
            boardPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(boardPanel);

            _cells = new TextBox[9, 9];
            _noteCells = new Button[9, 9];

            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    // Основное поле для ввода чисел
                    _cells[row, col] = new TextBox();
                    _cells[row, col].Size = new Size(50, 50);
                    _cells[row, col].Location = new Point(col * 50, row * 50);
                    _cells[row, col].Font = new Font("Arial", 20, FontStyle.Bold);
                    _cells[row, col].TextAlign = HorizontalAlignment.Center;
                    _cells[row, col].Tag = Tuple.Create(row, col);
                    _cells[row, col].Click += Cell_Click;
                    _cells[row, col].KeyPress += Cell_KeyPress; // Добавлен обработчик KeyPress
                    _cells[row, col].TabStop = false;
                    boardPanel.Controls.Add(_cells[row, col]);

                    // Поле для заметок
                    _noteCells[row, col] = new Button();
                    _noteCells[row, col].Size = new Size(50, 50);
                    _noteCells[row, col].Location = new Point(col * 50, row * 50);
                    _noteCells[row, col].Font = new Font("Arial", 7);
                    _noteCells[row, col].TextAlign = ContentAlignment.TopLeft;
                    _noteCells[row, col].BackColor = Color.Transparent;
                    _noteCells[row, col].FlatStyle = FlatStyle.Flat;
                    _noteCells[row, col].FlatAppearance.BorderSize = 0;
                    _noteCells[row, col].Enabled = false;
                    _noteCells[row, col].Visible = false;
                    boardPanel.Controls.Add(_noteCells[row, col]);
                    _noteCells[row, col].BringToFront();
                }
            }

            // Добавление толстых линий для разделения блоков 3x3
            for (int i = 1; i < 3; i++)
            {
                Label verticalLine = new Label();
                verticalLine.BorderStyle = BorderStyle.FixedSingle;
                verticalLine.BackColor = Color.Black;
                verticalLine.Size = new Size(2, 450);
                verticalLine.Location = new Point(i * 150 - 1, 0);
                boardPanel.Controls.Add(verticalLine);
                verticalLine.BringToFront();

                Label horizontalLine = new Label();
                horizontalLine.BorderStyle = BorderStyle.FixedSingle;
                horizontalLine.BackColor = Color.Black;
                horizontalLine.Size = new Size(450, 2);
                horizontalLine.Location = new Point(0, i * 150 - 1);
                boardPanel.Controls.Add(horizontalLine);
                horizontalLine.BringToFront();
            }
        }

        private void Cell_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Обрабатываем ввод только если выбрана ячейка
            if (_selectedCell == null)
            {
                e.Handled = true;
                return;
            }

            TextBox cell = (TextBox)sender;
            int row = _selectedCell.Item1;
            int col = _selectedCell.Item2;

            // Разрешаем только цифры от 1 до 9 и Backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
                return;
            }

            // Если вводится цифра
            if (char.IsDigit(e.KeyChar))
            {
                int num = int.Parse(e.KeyChar.ToString());

                // Сбрасываем подсветку проверки перед вводом новой цифры
                if (cell.BackColor == Color.LightGreen || cell.BackColor == Color.LightPink)
                {
                    cell.BackColor = _game.GetCell(row, col).IsFixed ? Color.LightGray : Color.White;
                }

                if (_notesMode)
                {
                    _game.GetCell(row, col).ToggleNote(num);
                    e.Handled = true; // Предотвращаем ввод в TextBox
                }
                else
                {
                    _game.SetCellValue(row, col, num);
                    cell.Text = num.ToString(); // Устанавливаем текст явно
                    e.Handled = true; // Предотвращаем дублирование ввода
                }

                UpdateUI();
                CheckGameState();
            }
            // Обработка Backspace
            else if (e.KeyChar == '\b')
            {
                _game.GetCell(row, col).Clear();
                cell.Text = "";
                e.Handled = true; // Предотвращаем стандартную обработку
                UpdateUI();
            }
        }

        private void Cell_Click(object sender, EventArgs e)
        {
            // Сбрасываем подсветку предыдущей ячейки
            if (_selectedCell != null)
            {
                _cells[_selectedCell.Item1, _selectedCell.Item2].BackColor =
                    _game.GetCell(_selectedCell.Item1, _selectedCell.Item2).IsFixed ?
                    Color.LightGray : Color.White;
            }

            TextBox cell = (TextBox)sender;
            _selectedCell = (Tuple<int, int>)cell.Tag;

            // Подсвечиваем новую выбранную ячейку
            cell.BackColor = Color.LightBlue;
            cell.Focus();
        }

        private void NewGame(Difficulty difficulty)
        {
            _game.GeneratePuzzleWithSolution(difficulty);
            _selectedCell = null;
            _gameTimer.Start();
            UpdateUI();
        }

        private void UpdateUI()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    var cell = _game.GetCell(row, col);
                    _cells[row, col].Text = cell.Value == 0 ? "" : cell.Value.ToString();
                    _cells[row, col].ReadOnly = cell.IsFixed;

                    // Не изменяем цвет если это выбранная ячейка
                    if (_selectedCell == null || row != _selectedCell.Item1 || col != _selectedCell.Item2)
                    {
                        _cells[row, col].BackColor = cell.IsFixed ? Color.LightGray : Color.White;
                    }

                    _cells[row, col].ForeColor = cell.IsFixed ? Color.Black : Color.Blue;
                    UpdateNotesDisplay(row, col);
                }
            }

            _lblTime.Text = $"Час: {_game.GetTimeString()}";
            _lblErrors.Text = $"Помилки: {_game.Errors}/{_game.MaxErrors}";
            _lblDifficulty.Text = $"Рівень: {_game.GetDifficultyString()}";
        }

        private void UpdateNotesDisplay(int row, int col)
        {
            var notes = _game.GetCell(row, col).Notes;
            string notesText = "";

            for (int i = 1; i <= 9; i++)
            {
                notesText += notes.Contains(i) ? i.ToString() : " ";
                if (i % 3 == 0 && i != 9) notesText += "\n";
                else notesText += " ";
            }

            _noteCells[row, col].Text = notesText.Trim();
            _noteCells[row, col].Visible = _notesMode && _game.GetCell(row, col).Value == 0;
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            if (_selectedCell == null) return;

            Button btn = (Button)sender;
            int selectedNumber = int.Parse(btn.Text);

            int row = _selectedCell.Item1;
            int col = _selectedCell.Item2;

            // Сбрасываем подсветку проверки перед вводом новой цифры
            if (_cells[row, col].BackColor == Color.LightGreen ||
                _cells[row, col].BackColor == Color.LightPink)
            {
                _cells[row, col].BackColor = _game.GetCell(row, col).IsFixed ?
                    Color.LightGray : Color.White;
            }

            if (_notesMode)
            {
                _game.GetCell(row, col).ToggleNote(selectedNumber);
            }
            else
            {
                _game.SetCellValue(row, col, selectedNumber);
                _cells[row, col].Text = selectedNumber.ToString(); // Явно устанавливаем текст
            }

            UpdateUI();
            CheckGameState();
            _cells[row, col].Focus();
        }

        private void BtnCheck_Click(object sender, EventArgs e)
        {
            if (_selectedCell == null)
            {
                MessageBox.Show("Спочатку виберіть клітинку для перевірки",
                                "Увага",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            int row = _selectedCell.Item1;
            int col = _selectedCell.Item2;
            var cell = _game.GetCell(row, col);

            if (cell.Value == 0)
            {
                MessageBox.Show("Обрана клітинка порожня",
                                "Увага",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            // Сохраняем текущее выделение
            var previouslySelected = _selectedCell;

            if (_game.GetSolutionForCell(row, col) == cell.Value)
            {
                _cells[row, col].BackColor = Color.LightGreen;
                MessageBox.Show("Ця цифра вірна!",
                                "Результат перевірки",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else
            {
                _cells[row, col].BackColor = Color.LightPink;
                MessageBox.Show("Ця цифра невірна!",
                                "Результат перевірки",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }

            // Восстанавливаем выделение после проверки
            _selectedCell = previouslySelected;
            _cells[row, col].Focus();
        }

        private void CheckGameState()
        {
            if (_game.IsCompleted())
            {
                _gameTimer.Stop();
                MessageBox.Show("Вітаємо! Ви успішно розв'язали судоку!", "Перемога",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (_game.Errors >= _game.MaxErrors)
            {
                _gameTimer.Stop();
                MessageBox.Show("Гра закінчена. Ви зробили забагато помилок.", "Поразка",
                                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            using (var difficultyDialog = new DifficultyDialog())
            {
                if (difficultyDialog.ShowDialog() == DialogResult.OK)
                {
                    NewGame(difficultyDialog.SelectedDifficulty);
                }
            }
        }

        private void BtnNotes_Click(object sender, EventArgs e)
        {
            _notesMode = !_notesMode;
            _btnNotes.BackColor = _notesMode ? Color.LightGreen : SystemColors.Control;
            _btnNotes.Text = _notesMode ? "Нотатки (ON)" : "Нотатки (OFF)";
            UpdateUI();
        }

        private void BtnUndo_Click(object sender, EventArgs e)
        {
            _game.Undo();
            UpdateUI();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (_selectedCell != null)
            {
                _game.GetCell(_selectedCell.Item1, _selectedCell.Item2).Clear();
                _cells[_selectedCell.Item1, _selectedCell.Item2].Text = ""; // Очищаем текст явно
                UpdateUI();
                _cells[_selectedCell.Item1, _selectedCell.Item2].Focus();
            }
        }

        private void BtnHint_Click(object sender, EventArgs e)
        {
            var hintCell = _game.GetHint();
            if (hintCell != null)
            {
                int correctNumber = _game.GetSolutionForCell(hintCell.Item1, hintCell.Item2);

                // Сбрасываем подсветку предыдущей выбранной ячейки
                if (_selectedCell != null)
                {
                    _cells[_selectedCell.Item1, _selectedCell.Item2].BackColor =
                        _game.GetCell(_selectedCell.Item1, _selectedCell.Item2).IsFixed ?
                        Color.LightGray : Color.White;
                }

                _selectedCell = hintCell;
                _cells[hintCell.Item1, hintCell.Item2].BackColor = Color.LightYellow;
                _cells[hintCell.Item1, hintCell.Item2].Focus();

                MessageBox.Show($"Підказка: у клітинці [{hintCell.Item1 + 1}, {hintCell.Item2 + 1}] має бути число {correctNumber}",
                                "Підказка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Немає доступних підказок або гра вже завершена",
                                "Підказка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }

        private void BtnSolve_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ви впевнені, що хочете побачити повний розв'язок? Це завершить гру.",
                              "Показати розв'язок",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _game.ShowFullSolution();
                _gameTimer.Stop();
                _selectedCell = null;

                // Подсвечиваем все решение
                for (int row = 0; row < 9; row++)
                {
                    for (int col = 0; col < 9; col++)
                    {
                        _cells[row, col].BackColor = Color.LightGreen;
                    }
                }

                UpdateUI();
                MessageBox.Show("Повний розв'язок відображено на полі",
                                "Розв'язок",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            _game.UpdateTime();
            _lblTime.Text = $"Час: {_game.GetTimeString()}";
        }

        private void SudokuForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (_selectedCell == null) return;

            int row = _selectedCell.Item1;
            int col = _selectedCell.Item2;

            // Сбрасываем подсветку проверки перед вводом с клавиатуры
            if (_cells[row, col].BackColor == Color.LightGreen ||
                _cells[row, col].BackColor == Color.LightPink)
            {
                _cells[row, col].BackColor = _game.GetCell(row, col).IsFixed ?
                    Color.LightGray : Color.White;
            }

            if (e.Control && e.KeyCode == Keys.Z) // Ctrl+Z - отмена
            {
                _game.Undo();
                UpdateUI();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Delete) // Del - очистить
            {
                _game.GetCell(row, col).Clear();
                _cells[row, col].Text = ""; // Очищаем текст явно
                UpdateUI();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.N) // N - переключить заметки
            {
                _notesMode = !_notesMode;
                _btnNotes.BackColor = _notesMode ? Color.LightGreen : SystemColors.Control;
                _btnNotes.Text = _notesMode ? "Нотатки (ON)" : "Нотатки (OFF)";
                UpdateUI();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.H) // H - подсказка
            {
                BtnHint_Click(null, null);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.C) // C - проверить
            {
                BtnCheck_Click(null, null);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.S) // S - решение
            {
                BtnSolve_Click(null, null);
                e.Handled = true;
            }
            // Убираем обработку цифровых клавиш, так как теперь они обрабатываются в KeyPress
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_gameTimer != null)
                {
                    _gameTimer.Stop();
                    _gameTimer.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }

    public class DifficultyDialog : Form
    {
        public Difficulty SelectedDifficulty { get; private set; } = Difficulty.Easy;

        public DifficultyDialog()
        {
            this.Text = "Оберіть рівень складності";
            this.ClientSize = new Size(300, 150);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblPrompt = new Label();
            lblPrompt.Text = "Оберіть рівень складності:";
            lblPrompt.Location = new Point(20, 20);
            lblPrompt.AutoSize = true;
            this.Controls.Add(lblPrompt);

            ComboBox cmbDifficulty = new ComboBox();
            cmbDifficulty.Items.AddRange(new object[] { "Легкий", "Середній", "Важкий" });
            cmbDifficulty.SelectedIndex = 0;
            cmbDifficulty.Location = new Point(20, 50);
            cmbDifficulty.Size = new Size(250, 30);
            this.Controls.Add(cmbDifficulty);

            Button btnOk = new Button();
            btnOk.Text = "OK";
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(120, 90);
            btnOk.Size = new Size(70, 30);
            this.Controls.Add(btnOk);

            Button btnCancel = new Button();
            btnCancel.Text = "Скасувати";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(200, 90);
            btnCancel.Size = new Size(70, 30);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;

            cmbDifficulty.SelectedIndexChanged += (s, e) =>
            {
                SelectedDifficulty = (Difficulty)cmbDifficulty.SelectedIndex;
            };
        }
    }

    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    public class Cell
    {
        public int Value { get; private set; }
        public bool IsFixed { get; }
        public List<int> Notes { get; }
        public int Row { get; }
        public int Column { get; }

        public Cell(int row, int column, int value = 0, bool isFixed = false)
        {
            Row = row;
            Column = column;
            Value = value;
            IsFixed = isFixed;
            Notes = new List<int>();
        }

        public void SetValue(int value)
        {
            if (!IsFixed && value >= 0 && value <= 9)
            {
                Value = value;
                if (value != 0) Notes.Clear();
            }
        }

        public void Clear()
        {
            if (!IsFixed)
            {
                Value = 0;
                Notes.Clear();
            }
        }

        public void ToggleNote(int note)
        {
            if (Value == 0 && !IsFixed && note >= 1 && note <= 9)
            {
                if (Notes.Contains(note))
                    Notes.Remove(note);
                else
                    Notes.Add(note);
            }
        }
    }

    public class SudokuBoard
    {
        private readonly Cell[,] _cells = new Cell[9, 9];

        public SudokuBoard()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    _cells[row, col] = new Cell(row, col);
                }
            }
        }

        public Cell GetCell(int row, int col) => _cells[row, col];

        public void InitializeBoard(int[,] values, bool[,] fixedCells)
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    _cells[row, col] = new Cell(row, col, values[row, col], fixedCells[row, col]);
                }
            }
        }

        public bool IsValidPlacement(int row, int col, int num)
        {
            // Проверка строки
            for (int c = 0; c < 9; c++)
            {
                if (c != col && _cells[row, c].Value == num) return false;
            }

            // Проверка столбца
            for (int r = 0; r < 9; r++)
            {
                if (r != row && _cells[r, col].Value == num) return false;
            }

            // Проверка блока 3x3
            int blockRow = row / 3 * 3;
            int blockCol = col / 3 * 3;

            for (int r = blockRow; r < blockRow + 3; r++)
            {
                for (int c = blockCol; c < blockCol + 3; c++)
                {
                    if (r != row && c != col && _cells[r, c].Value == num) return false;
                }
            }

            return true;
        }

        public bool IsCompleted()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (_cells[row, col].Value == 0 || !IsValidPlacement(row, col, _cells[row, col].Value))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public Tuple<int, int> FindEmptyCell()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (_cells[row, col].Value == 0)
                    {
                        return Tuple.Create(row, col);
                    }
                }
            }
            return null;
        }
    }

    public class SudokuGame
    {
        private readonly SudokuBoard _board = new SudokuBoard();
        private readonly Stack<Tuple<int, int, int>> _moveHistory = new Stack<Tuple<int, int, int>>();

        public int Errors { get; private set; }
        public int MaxErrors { get; } = 3;
        public Difficulty GameDifficulty { get; private set; }
        public int[,] Solution { get; private set; }

        private DateTime _startTime;
        private TimeSpan _elapsedTime;

        public void GeneratePuzzleWithSolution(Difficulty difficulty)
        {
            GameDifficulty = difficulty;
            ResetGame();

            int[,] board = new int[9, 9];
            bool[,] fixedCells = new bool[9, 9];

            // Сначала генерируем полное решение
            Solution = new int[9, 9];
            SudokuGenerator.GenerateFullBoard(Solution);

            // Создаем головоломку на основе решения
            Array.Copy(Solution, board, Solution.Length);

            int cellsToRemove = 0;
            switch (difficulty)
            {
                case Difficulty.Easy: cellsToRemove = 40; break;
                case Difficulty.Medium: cellsToRemove = 50; break;
                case Difficulty.Hard: cellsToRemove = 60; break;
            }

            SudokuGenerator.RemoveNumbers(board, fixedCells, cellsToRemove);
            _board.InitializeBoard(board, fixedCells);
            _startTime = DateTime.Now;
        }

        public void ResetGame()
        {
            _board.InitializeBoard(new int[9, 9], new bool[9, 9]);
            Errors = 0;
            _moveHistory.Clear();
            _elapsedTime = TimeSpan.Zero;
            Solution = null;
        }

        public Cell GetCell(int row, int col) => _board.GetCell(row, col);

        public void SetCellValue(int row, int col, int value)
        {
            var cell = _board.GetCell(row, col);
            if (cell.IsFixed) return;

            _moveHistory.Push(Tuple.Create(row, col, cell.Value));
            cell.SetValue(value);

            if (value != 0 && !_board.IsValidPlacement(row, col, value))
            {
                Errors++;
            }
        }

        public void Undo()
        {
            if (_moveHistory.Count == 0) return;

            var lastMove = _moveHistory.Pop();
            _board.GetCell(lastMove.Item1, lastMove.Item2).SetValue(lastMove.Item3);
            if (Errors > 0) Errors--;
        }

        public void UpdateTime() => _elapsedTime = DateTime.Now - _startTime;

        public string GetTimeString() => $"{_elapsedTime.Minutes:00}:{_elapsedTime.Seconds:00}";

        public string GetDifficultyString()
        {
            switch (GameDifficulty)
            {
                case Difficulty.Easy: return "Легкий";
                case Difficulty.Medium: return "Середній";
                case Difficulty.Hard: return "Важкий";
                default: return "Невідомий";
            }
        }

        public bool IsCompleted() => _board.IsCompleted();

        public Tuple<int, int> GetHint()
        {
            if (Solution == null) return null;

            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (_board.GetCell(row, col).Value == 0)
                    {
                        return Tuple.Create(row, col);
                    }
                }
            }
            return null;
        }

        public int GetSolutionForCell(int row, int col)
        {
            return Solution?[row, col] ?? 0;
        }

        public void ShowFullSolution()
        {
            if (Solution == null) return;

            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    _board.GetCell(row, col).SetValue(Solution[row, col]);
                }
            }
        }
    }

    public static class SudokuGenerator
    {
        private static readonly Random _random = new Random();

        public static void GenerateFullBoard(int[,] board)
        {
            FillDiagonalBlocks(board);
            SolveBoard(board);
        }

        private static void FillDiagonalBlocks(int[,] board)
        {
            for (int block = 0; block < 3; block++)
            {
                FillBlock(board, block * 3, block * 3);
            }
        }

        private static void FillBlock(int[,] board, int startRow, int startCol)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Shuffle(numbers);

            int index = 0;
            for (int row = startRow; row < startRow + 3; row++)
            {
                for (int col = startCol; col < startCol + 3; col++)
                {
                    board[row, col] = numbers[index++];
                }
            }
        }

        public static bool SolveBoard(int[,] board)
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (board[row, col] == 0)
                    {
                        for (int num = 1; num <= 9; num++)
                        {
                            if (IsValidPlacement(board, row, col, num))
                            {
                                board[row, col] = num;

                                if (SolveBoard(board))
                                {
                                    return true;
                                }

                                board[row, col] = 0;
                            }
                        }
                        return false;
                    }
                }
            }
            return true;
        }

        private static bool IsValidPlacement(int[,] board, int row, int col, int num)
        {
            // Проверка строки
            for (int c = 0; c < 9; c++)
            {
                if (board[row, c] == num) return false;
            }

            // Проверка столбца
            for (int r = 0; r < 9; r++)
            {
                if (board[r, col] == num) return false;
            }

            // Проверка блока 3x3
            int blockRow = row / 3 * 3;
            int blockCol = col / 3 * 3;

            for (int r = blockRow; r < blockRow + 3; r++)
            {
                for (int c = blockCol; c < blockCol + 3; c++)
                {
                    if (board[r, c] == num) return false;
                }
            }

            return true;
        }

        public static void RemoveNumbers(int[,] board, bool[,] fixedCells, int cellsToRemove)
        {
            List<Tuple<int, int>> positions = new List<Tuple<int, int>>();

            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    positions.Add(Tuple.Create(row, col));
                }
            }

            Shuffle(positions);

            int removed = 0;
            foreach (var pos in positions)
            {
                if (removed >= cellsToRemove) break;

                int row = pos.Item1;
                int col = pos.Item2;

                int temp = board[row, col];
                board[row, col] = 0;

                // Проверяем, что головоломка имеет единственное решение
                int[,] tempBoard = (int[,])board.Clone();
                if (CountSolutions(tempBoard) > 1)
                {
                    board[row, col] = temp; // Возвращаем число обратно
                }
                else
                {
                    fixedCells[row, col] = false;
                    removed++;
                }
            }

            // Помечаем оставшиеся клетки как фиксированные
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (board[row, col] != 0)
                    {
                        fixedCells[row, col] = true;
                    }
                }
            }
        }

        private static int CountSolutions(int[,] board)
        {
            int count = 0;
            CountSolutionsInternal((int[,])board.Clone(), ref count);
            return count;
        }

        private static bool CountSolutionsInternal(int[,] board, ref int count)
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (board[row, col] == 0)
                    {
                        for (int num = 1; num <= 9; num++)
                        {
                            if (IsValidPlacement(board, row, col, num))
                            {
                                board[row, col] = num;

                                if (CountSolutionsInternal(board, ref count))
                                {
                                    return true;
                                }

                                board[row, col] = 0;

                                // Ограничиваем количество проверяемых решений
                                if (count >= 2) return false;
                            }
                        }
                        return false;
                    }
                }
            }
            count++;
            return false;
        }

        private static void Shuffle<T>(List<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}