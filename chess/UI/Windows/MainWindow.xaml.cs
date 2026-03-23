using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using chess.Services;
using chess.Enum;
using ChessDotNet;
using chess.AI.Internal;
using chess.AI.External;
using chess.UI.Controls;

namespace chess
{
    public partial class MainWindow : Window
    {
        private readonly ChessRules game = new ChessRules();
        private readonly BoardUI BoardUI;
        private readonly DispatcherTimer timer;
        private readonly Crosshair crosshairControl;
        private readonly ChessAiEngine Ai;
        private readonly StockfishEngine stockfish;
        private readonly AIService AIService;
        private readonly DispatcherTimer gameClock;
        private bool Is = false;

        private bool mouseMove = false;

        private int whiteTime;
        private int blackTime;

        // ===================== 🏹 ARROWS =====================
        private Point? arrowStart = null;
        private Line currentArrow = null;
        // =====================================================

        public MainWindow(int Minutes, int boardNumber)
        {
            InitializeComponent();

            stockfish = new StockfishEngine(@"D:\Downloads\stockfish-windows-x86-64-avx2\stockfish\stockfish-windows-x86-64-avx2.exe");
            BoardUI = new BoardUI(ChessCanvas, game, boardNumber);
            Ai = new ChessAiEngine(BoardUI, Player.Black);
            crosshairControl = new Crosshair(ChessCanvas);
            AIService = new AIService(Ai, stockfish);

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(50);
            timer.Tick += Timer_Tick;
            timer.Start();

            this.MouseUp += MainWindow_MouseUp;
            this.MouseMove += MainWindow_MouseMove;

            gameClock = new DispatcherTimer();
            gameClock.Interval = TimeSpan.FromSeconds(1);
            gameClock.Tick += GameClock_Tick;
            gameClock.Start();
            SetGameTime(Minutes);

            MouseDown += MainWindow_MouseDown;
            KeyDown += MainWindow_KeyDown;
            this.Closed += (s, e) => AIService.Dispose();
        }

        private void MainWindow_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            //if (mouseMove)
            //{

            //}
        }

        private void MainWindow_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            
            //if (e.ChangedButton == System.Windows.Input.MouseButton.Left)
            //{
            //    Is = true;
            //}

            //mouseMove = false;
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
            Player CurrentPlayer = game.CurrentPlayer();
            if (CurrentPlayer == Player.Black)
            {
                string fen = BoardUI.BoardToFEN();
                string bestmove = await AIService.GetMoveAsync(fen, AILevel.Grandmaster);
                string from = bestmove.Substring(0, 2);
                string to = bestmove.Substring(2, 2);
                BoardUI.TryMove(from, to);
            }
        }

        private void MainWindow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            BoardUI.Tile_Click(sender, e);
            if(e.MouseDevice.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                OverlayCanvas.Children.Clear();
            }
            //if (e.RightButton == System.Windows.Input.MouseButtonState.Pressed)
            //{
            //    mouseMove = true;
            //}
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            UpdateGameStateUI();

            //if (Is)
            //{
            //    Is = false;

            //    string fen = BoardUI.BoardToFEN();
            //    string bestmove = await AIService.GetMoveAsync(fen, AILevel.Grandmaster);
            //    string from = bestmove.Substring(0, 2);
            //    string to = bestmove.Substring(2, 2);
            //    BoardUI.TryMove(from, to);
            //}
        }

        private void UpdateGameStateUI()
        {
            HideCrosshair();
            UpdateCheckState();
            UpdateCheckmateState();
            HandleDraw();
            HandleTimeout();
        }

        private void HideCrosshair()
        {
            crosshairControl.CrosshairImage.Visibility = Visibility.Hidden;
            crosshairControl.Arrow.Visibility = Visibility.Hidden;
        }

        private void UpdateCheckState()
        {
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
        }

        private void UpdateCheckmateState()
        {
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
        }

        private void HandleDraw()
        {
            if (game.IsDraw())
            {
                gameClock.Stop();
                MessageBox.Show("The game is a draw!");
            }
        }

        private void HandleTimeout()
        {
            if (whiteTime == 0)
            {
                StopTimersAndShowWinner("Black");
            }
            else if (blackTime == 0)
            {
                StopTimersAndShowWinner("White");
            }
        }

        private void StopTimersAndShowWinner(string winner)
        {
            timer.Stop();
            gameClock.Stop();
            MessageBox.Show($"{winner} wins on time!");
            StartWindow mainWindow = new StartWindow();
            mainWindow.Show();
            this.Close();
        }

        // ===================== 🏹 ARROW EVENTS =====================

        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.RightButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                arrowStart = e.GetPosition(OverlayCanvas);

                currentArrow = new Line
                {
                    Stroke = Brushes.Red,
                    StrokeThickness = 4,
                    X1 = arrowStart.Value.X,
                    Y1 = arrowStart.Value.Y,
                    X2 = arrowStart.Value.X,
                    Y2 = arrowStart.Value.Y
                };

                OverlayCanvas.Children.Add(currentArrow);
            }
        }

        private void Overlay_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (arrowStart != null && currentArrow != null)
            {
                Point pos = e.GetPosition(OverlayCanvas);
                currentArrow.X2 = pos.X;
                currentArrow.Y2 = pos.Y;
            }
        }

        private void Overlay_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (currentArrow != null)
            {
                DrawArrowHead(currentArrow);
            }

            arrowStart = null;
            currentArrow = null;
        }

        private void DrawArrowHead(Line line)
        {
            double angle = Math.Atan2(line.Y2 - line.Y1, line.X2 - line.X1);

            double length = 15;
            double angleOffset = Math.PI / 6;

            Point p1 = new Point(
                line.X2 - length * Math.Cos(angle - angleOffset),
                line.Y2 - length * Math.Sin(angle - angleOffset));

            Point p2 = new Point(
                line.X2 - length * Math.Cos(angle + angleOffset),
                line.Y2 - length * Math.Sin(angle + angleOffset));

            Polygon arrowHead = new Polygon
            {
                Fill = Brushes.Red,
                Points = new PointCollection
                {
                    new Point(line.X2, line.Y2),
                    p1,
                    p2
                }
            };

            OverlayCanvas.Children.Add(arrowHead);
        }

        // ==========================================================
    }
}