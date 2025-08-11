using System.Timers;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
        private string[,] board = new string[3, 3];
        private string currentPlayer = "X";
        private bool isPvE = false;
        private bool gameEnded = false;
        private Button[,] buttons = new Button[3, 3];
        private Random rand = new Random();
        private System.Windows.Forms.Timer computerMoveTimer;
        public Form1()
        {
            InitializeComponent();
            SetupTimer();
            SetupBoard();
            InitializeGame();
            btnNewGame.Click += btnNewGame_Click;
            btnToggleMode.Click += btnToggleMode_Click;

        }
        private void SetupTimer()
        {
            computerMoveTimer = new System.Windows.Forms.Timer();
            computerMoveTimer.Interval = 600;
            computerMoveTimer.Tick += (s, e) =>
            {
                computerMoveTimer.Stop();
                if (!gameEnded && isPvE && currentPlayer == "O")
                {
                    ComputerMove();
                }
            };
        }
        private void SetupBoard()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    string btnName = $"btn{i}{j}";
                    Button btn = this.Controls.Find(btnName, true).FirstOrDefault() as Button;
                    if (btn != null)
                    {
                        btn.Click += ButtonClick;
                        btn.Font = new Font("Arial", 60, FontStyle.Bold);
                        buttons[i, j] = btn;
                    }
                }
            }
        }

        private void InitializeGame()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    board[i, j] = "";
                    buttons[i, j].Text = "";
                    buttons[i, j].BackColor = SystemColors.ButtonFace;
                }
            }
            currentPlayer = "X";
            gameEnded = false;
            lblStatus.Text = isPvE ? "Вы играете за Х. Ваш ход." : "Ходит: Х";
        }
        private void ButtonClick(object sender, EventArgs e)
        {
            if (gameEnded) return;

            Button clickedBtn = sender as Button;
            if (clickedBtn == null) return;

            (int row, int col) = FindButtonPosition(clickedBtn);
            if (row == -1 || col == -1 || board[row, col] != "") return;

            if (isPvE && currentPlayer != "X") return;

            MakeMove(row, col);

            if (!gameEnded && isPvE && currentPlayer == "O")
            {
                computerMoveTimer.Start();
            }

        }

        private (int row, int col) FindButtonPosition(Button btn)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (buttons[i, j] == btn)
                    {
                        return (i, j);
                    }
                }
            }

            return (-1, -1);
        }
        private void MakeMove(int row, int col)
        {
            board[row, col] = currentPlayer;
            buttons[row, col].Text = currentPlayer;
            buttons[row, col].ForeColor = (currentPlayer == "X") ? Color.Blue : Color.Red;

            if (CheckWin(currentPlayer, out List<(int, int)> winCells))
            {
                HighlightWinCells(winCells);
                lblStatus.Text = $"Игрок {currentPlayer} победил!";
                gameEnded = true;
            }
            else if (CheckDraw())
            {
                lblStatus.Text = "Ничья!";
                gameEnded = true;
            }
            else
            {
                currentPlayer = (currentPlayer == "X") ? "O" : "X";
                lblStatus.Text = isPvE && currentPlayer == "O" ?
                    "Компьютер думает..."
                    : $"Ходит: {currentPlayer}";
            }
        }
        private bool CheckWin(string player, out List<(int, int)> winCells)
        {
            winCells = null;

            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player)
                {
                    winCells = new List<(int, int)> { (i, 0), (i, 1), (i, 2) };
                    return true;
                }
            }

            for (int j = 0; j < 3; j++)
            {
                if (board[0, j] == player && board[1, j] == player && board[2, j] == player)
                {
                    winCells = new List<(int, int)> { (0, j), (1, j), (2, j) };
                    return true;
                }
            }
            if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
            {
                winCells = new List<(int, int)> { (0, 0), (1, 1), (2, 2) };
                return true;
            }

            if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
            {
                winCells = new List<(int, int)> { (0, 2), (1, 1), (2, 0) };
                return true;
            }

            return false;
        }
        private void HighlightWinCells(List<(int, int)> cells)
        {
            foreach (var (row, col) in cells)
            {
                buttons[row, col].BackColor = Color.Green;
            }
        }
        private bool CheckDraw()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {

                    if (board[i, j] == "")
                    {
                        return false;
                    }
                }

            }

            return false;
        }

        private void ComputerMove()
        {
            if (gameEnded) return;

            (int row, int col) = GetBestMove();

            if (row != -1 && col != -1)
            {
                MakeMove(row, col);
            }
        }
        private (int row, int col) GetBestMove()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {

                    if (board[i, j] == "")
                    {
                        board[i, j] = "O";
                        if(CheckWin("O", out _))
                        {
                            board[i, j] = "";
                            return (i, j);
                        }
                        board[i, j] = "";
                    }
                } 
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[i,j] == "")
                    {
                        board[i, j] = "X";

                        if(CheckWin("X",out _))
                        {
                            board[i, j] = ""; 
                            return (i, j);
                        }

                        board[i, j] = "";
                    }
                }
            }

            List<(int, int)> emptyCells = new List<(int, int)>();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[i,j] == "")
                    {
                        emptyCells.Add((i, j));
                    }
                }
            }


            return emptyCells.Count > 0 ? emptyCells[rand.Next(emptyCells.Count)] : (-1, -1);
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            computerMoveTimer.Stop();
            InitializeGame();
        }
        private void btnToggleMode_Click(object sender, EventArgs e)
        {
            computerMoveTimer.Stop();
            isPvE = !isPvE;
            btnToggleMode.Text = isPvE ? "Режим: PvE" : "Режим: PvP";
            InitializeGame();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
