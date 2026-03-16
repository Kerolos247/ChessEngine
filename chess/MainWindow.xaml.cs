using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using chess.Services;
using chess.Enum;
using ChessDotNet;
using chess.AI.Internal;
using chess.AI.External;

namespace chess
{
    public partial class MainWindow : Window
    {
        private ChessRules game = new ChessRules();
        private BoardUI BoardUI;
        private DispatcherTimer timer;
        private Crosshair crosshairControl;
        private ChessAiEngine Ai;
        StockfishEngine stockfish;
        AIService AIService;

       
        private DispatcherTimer gameClock;
        private int whiteTime;
        private int blackTime;
        

        public MainWindow(int Minutes)
        {
            InitializeComponent();
            stockfish = new StockfishEngine(@"D:\Downloads\stockfish-windows-x86-64-avx2\stockfish\stockfish-windows-x86-64-avx2.exe");
            BoardUI = new BoardUI(ChessCanvas, game);
            Ai = new ChessAiEngine(BoardUI, Player.Black);
            crosshairControl = new Crosshair(ChessCanvas);
            AIService = new AIService(Ai, stockfish);

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(50);
            timer.Tick += Timer_Tick;
            timer.Start();

           
            gameClock = new DispatcherTimer();
            gameClock.Interval = TimeSpan.FromSeconds(1);
            gameClock.Tick += GameClock_Tick;
            gameClock.Start();
            SetGameTime(Minutes);

            MouseDown += MainWindow_MouseDown;
            KeyDown += MainWindow_KeyDown;
            this.Closed += (s, e) => AIService.Dispose();
        }
        private void SetGameTime(int minutes)
        {
            whiteTime = minutes * 60;
            blackTime = minutes * 60;

           
            BottomTimerText.Text = TimeSpan.FromSeconds(whiteTime).ToString(@"mm\:ss");
            TopTimerText.Text = TimeSpan.FromSeconds(blackTime).ToString(@"mm\:ss");
        }


        private void GameClock_Tick(object sender, EventArgs e)
        {
            Player CurrentPlayer = game.CurrentPlayer();
            if (CurrentPlayer == Player.White)
            {
                if (whiteTime > 0) 
                    whiteTime--;
            }
            else
            {
                if (blackTime > 0) blackTime--;
            }
            BottomTimerText.Text = TimeSpan.FromSeconds(whiteTime).ToString(@"mm\:ss");
            TopTimerText.Text = TimeSpan.FromSeconds(blackTime).ToString(@"mm\:ss");
        }

        private async void MainWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            string fen = BoardUI.BoardToFEN();
            string bestmove = await AIService.GetMoveAsync(fen, AILevel.CandidateMaster);
            string from = bestmove.Substring(0, 2);
            string to = bestmove.Substring(2, 2);
            BoardUI.TryMove(from, to);
        }

        private void MainWindow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            BoardUI.Tile_Click(sender, e);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateCheckHighlight();
            


        }

        private void UpdateCheckHighlight()
        {
            crosshairControl.CrosshairImage.Visibility = Visibility.Hidden;
            crosshairControl.Arrow.Visibility = Visibility.Hidden;

            if (game.IsInCheck(Player.White))
            {
                string square = BoardUI.GetKingSquare(Player.White);
                crosshairControl.MoveCrosshairTo(square);
            }
            else if (game.IsInCheck(Player.Black))
            {
                string square = BoardUI.GetKingSquare(Player.Black);
                crosshairControl.MoveCrosshairTo(square);
            }

            if (game.IsCheckMate(Player.White))
            {
                string square = BoardUI.GetKingSquare(Player.White);
                crosshairControl.MoveArrowCheckmate(square);
                gameClock.Stop(); 
            }
            else if (game.IsCheckMate(Player.Black))
            {
                string square = BoardUI.GetKingSquare(Player.Black);
                crosshairControl.MoveArrowCheckmate(square);
                gameClock.Stop(); 
            }

            if (game.IsDraw())
            {
                gameClock.Stop();
                MessageBox.Show("The game is a draw!");
            }
            if (whiteTime == 0)
            {
                timer.Stop();
                gameClock.Stop();
                MessageBox.Show("Black wins on time!");
                StartWindow mainWindow = new StartWindow();
                mainWindow.Show();
                this.Close();

            }
            else if (blackTime == 0)
            {
                timer.Stop();
                gameClock.Stop();
                MessageBox.Show("White wins on time!");
                StartWindow mainWindow = new StartWindow();
                mainWindow.Show();
                this.Close();
            }

        }
    }
}