using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using chess.Services;
using chess.Enum;
using ChessDotNet;
using chess.UI.Controls;
using chess.Core;
using chess.Infrastructure.StockfishEngine;
using chess.Engine;
using chess.UI.Effects;
using chess.Models;
using System.Windows.Media.Animation;
using System.Diagnostics;
using System.Windows.Input;
using System.Runtime.CompilerServices;

namespace chess
{
    public partial class MainPage : Page
    {
        
        private readonly ChessRules game;
        private readonly BoardUI boardUI;
        private DispatcherTimer Game_Loop;
        private readonly Crosshair crosshairControl;
        private readonly ChessAiEngine Ai;
        private readonly StockfishEngine Analsisstockfish;
        private readonly StockfishEngine Playingstockfish;
        private readonly StockfishEngine Calculate;
        private readonly AIService AIService;
        private DispatcherTimer gameClock;
        private readonly TimeManagement timeMangment;
        private readonly BoardOverlay boardOverlay;
        private AILevel Ailevel;
        List<move> movesList = new List<move>();

       
        private bool _isDraggingChessPiece = false;

        public MainPage(int Minutes, int boardNumber, AILevel Ailevel = AILevel.None)
        {
            InitializeComponent();

            this.Ailevel = Ailevel;
            boardOverlay = new BoardOverlay();
            timeMangment = new TimeManagement(Minutes);
            game = new ChessRules();

            boardUI = new BoardUI(ChessCanvas, game, boardNumber);



            crosshairControl = new Crosshair(ChessCanvas);

            string stockfishPath = @"D:\Downloads\stockfish-windows-x86-64-avx2\stockfish\stockfish-windows-x86-64-avx2.exe";

            Playingstockfish = new StockfishEngine(stockfishPath);
            Analsisstockfish = new StockfishEngine(stockfishPath);
            Calculate=new StockfishEngine(stockfishPath);

            Ai = new ChessAiEngine(boardUI, Player.Black);

            AIService = new AIService(Ai, Playingstockfish);

            boardUI.MoveResult += BoardUI_MoveResult;
            boardUI.Calculate += Calaculate_Eval;

            boardUI.IsEatMove += BoardUI_IsEatMove;

            this.Loaded += (s, e) =>
            {
                var window = Window.GetWindow(this);
                if (window != null)
                {
                    window.MouseDown += MainWindow_MouseDown;
                    window.KeyDown += MainWindow_KeyDown;
                }
            };

            this.Unloaded += (s, e) =>
            {
                try
                {
                    Playingstockfish?.Dispose();
                    Analsisstockfish?.Dispose();
                    AIService?.Dispose();
                    Game_Loop?.Stop();
                    gameClock?.Stop();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error during cleanup: {ex.Message}");
                }
            };

            SetupGameLoop();
            SetupGameClock();
            InitializeTimersUI();
        }

        private void BoardUI_IsEatMove(string obj)
        {
            AddCapturedPiece(obj);
        }

        private void SetupGameLoop()
        {
            Game_Loop = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(40)
            };
            Game_Loop.Tick += Game_Loop_Tick;
            Game_Loop.Start();
        }

        private void SetupGameClock()
        {
            gameClock = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            gameClock.Tick += GameClock_Tick;
            gameClock.Start();
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to quit the game?", "Exit Game", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                NavigationService?.Navigate(new StartPage());
            }
        }

        private void InitializeTimersUI()
        {
            SetFormattingBlack(timeMangment.GetBlackTime());
            SetFormattingWhite(timeMangment.GetWhiteTime());
        }

        private void BoardUI_MoveResult(bool obj)
        {
            //Task<string> GetMoveTacticsAsync(string fenBefore, string move, string fenAfter)
           
            if (obj)
            {
                string fen = boardUI.BoardToFEN();
                UpdateEvalBar(fen);
            }
        }
        private async void Calaculate_Eval(string fenBefor, string fenAfter, string move)
        {
            try
            {
               
                string report = await Calculate.GetMoveTacticsAsync(fenBefor, move, fenAfter); 
                string mood = DetermineMood(report);

              
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error during calculating tactics: {ex.Message}");
            }
        }

        
        private string DetermineMood(string report)
        {
            string r = report.ToLower();
            if (r.Contains("blunder")) return "bad";
            if (r.Contains("inaccuracy")) return "Inaccuracy";
            if (r.Contains("mistak")) return "mistak";
            return "good";
        }

        private async void UpdateEvalBar(string fen)
        {
            StockfishAnalysis analysis = await Analsisstockfish.AnalyzePositionAsync(fen);
            UpdateEvalBarFromStockfish(analysis);
        }

        private async void Game_Loop_Tick(object? sender, EventArgs e)
        {
            crosshairControl.HideCrosshair();
            HandleCheck();
            HandleCheckmate();
            HandleDraw();
            AiPlay(Ailevel);

            if (timeMangment.IsTimeOver())
            {
                StopGame();
                if (timeMangment.GetWinner() == Player.Black)
                    MessageBox.Show("Black wins on time!");
                else
                    MessageBox.Show("White wins on time!");

                CloseWindowAndStart();
            }
        }

        private async void AiPlay(AILevel Ailevel)
        {
            if (Ailevel == AILevel.None) return;
            Player CurrentPlayer = game.CurrentPlayer();

            if (CurrentPlayer == Player.Black)
            {
                string fen = boardUI.BoardToFEN();
                string bestmove = await AIService.GetMoveAsync(fen, Ailevel);
                string from = bestmove.Substring(0, 2);
                string to = bestmove.Substring(2, 2);
                string fenafter = boardUI.BoardToFEN();
                boardUI.TryMove(from, to);

                move newMove = new move { From = from, To = to };
                movesList.Add(newMove);
            }
        }

        private void GameClock_Tick(object sender, EventArgs e)
        {
            Player CurrentPlayer = game.CurrentPlayer();
            if (CurrentPlayer == Player.White)
                timeMangment.DecreaseWhiteTime();
            else
                timeMangment.DecreaseBlackTime();

            this.BottomTimerText.Text = timeMangment.GetFormattedTimeWhite();
            this.TopTimerText.Text = timeMangment.GetFormattedTimeBlack();
        }

        private void SetFormattingBlack(int Seconde)
            => this.TopTimerText.Text = TimeSpan.FromSeconds(Seconde).ToString(@"mm\:ss");
        private void SetFormattingWhite(int Seconde)
            => this.BottomTimerText.Text = TimeSpan.FromSeconds(Seconde).ToString(@"mm\:ss");

        private async void MainWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (movesList.Count > 0)
                boardUI.MovePieceUI(movesList[0].To, movesList[0].From);
        }

        private void MainWindow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.OriginalSource != OverlayCanvas &&
                !(e.OriginalSource is System.Windows.FrameworkContentElement) &&
                !OverlayCanvas.IsAncestorOf(e.OriginalSource as System.Windows.DependencyObject))
            {
                return;
            }

          
            if (e.ChangedButton == MouseButton.Left && e.MouseDevice.LeftButton == MouseButtonState.Pressed)
            {
                _isDraggingChessPiece = true;
            }

            boardUI.Tile_Click(sender, e);

           

            if (e.MouseDevice.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                OverlayCanvas.Children.Clear();
            }
        }

        private void HandleCheck()
        {
            if (game.IsInCheck(Player.White))
            {
                string? square = boardUI.GetKingSquare(Player.White);
                crosshairControl.MovementCrosshair(square);
            }
            else if (game.IsInCheck(Player.Black))
            {
                string? square = boardUI.GetKingSquare(Player.Black);
                crosshairControl.MovementCrosshair(square);
            }
        }

        private void HandleCheckmate()
        {
            if (game.IsCheckMate(Player.White))
            {
                string? square = boardUI.GetKingSquare(Player.White);
                crosshairControl.MovementArrow(square);
                gameClock.Stop();
            }
            else if (game.IsCheckMate(Player.Black))
            {
                string? square = boardUI.GetKingSquare(Player.Black);
                crosshairControl.MovementArrow(square);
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

        private void StopGame()
        {
            Game_Loop.Stop();
            gameClock.Stop();
        }

        private void CloseWindowAndStart()
        {
            NavigationService?.Navigate(new StartPage());
        }

        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {

            if (e.RightButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                Point pos = e.GetPosition(OverlayCanvas);
                boardOverlay.SetArrowStart(pos);
                Line newLine = boardOverlay.CreateLine();
                if (newLine != null)
                {
                    boardOverlay.SetCurrentArrow(newLine);
                    OverlayCanvas.Children.Add(newLine);
                }
            }
        }

        private void Overlay_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (boardOverlay.GetArrowStart() != null && boardOverlay.GetCurrentArrow() != null)
            {
                Point pos = e.GetPosition(OverlayCanvas);
                boardOverlay.UpdateLine(pos);
            }
        }

        private void Overlay_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
           
            if (e.ChangedButton == MouseButton.Left && _isDraggingChessPiece)
            {
                _isDraggingChessPiece = false;

              
                boardUI.Tile_Click(sender, e);
                return;
            }

          
            DrawArrowHead();
            boardOverlay.Restart();
        }

        private void DrawArrowHead()
        {
            var head = boardOverlay.DrawArrowHead();
            if (head != null)
            {
                OverlayCanvas.Children.Add(head);
            }
        }

        private void UpdateEvalBarFromStockfish(StockfishAnalysis analysis)
        {
            double percent;
            if (analysis.mate != 0)
                percent = analysis.mate > 0 ? 1.0 : 0.0;
            else
                percent = NormalizeEval(analysis.eval);

            SetEvalBar(percent);
        }

        private double NormalizeEval(double eval)
        {
            double clampedEval = Math.Max(-10.0, Math.Min(10.0, eval));
            return 1.0 / (1.0 + Math.Exp(-clampedEval / 4.0));
        }

        private void SetEvalBar(double whitePercent)
        {
            double totalHeight = EvalBarBackground.ActualHeight;
            if (totalHeight <= 0) totalHeight = 512;
            double targetHeight = totalHeight * whitePercent;
            targetHeight = Math.Max(0, Math.Min(totalHeight, targetHeight));

            DoubleAnimation heightAnimation = new DoubleAnimation
            {
                To = targetHeight,
                Duration = TimeSpan.FromMilliseconds(600),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            WhiteEvalPart.BeginAnimation(Border.HeightProperty, heightAnimation);
        }

        private bool IsWhitePiece(string piece)
        {
            return piece == "♙" || piece == "♖" || piece == "♘" ||
                   piece == "♗" || piece == "♕" || piece == "♔";
        }


        private void AddCapturedPiece(string piece)
        {
            bool isWhite = IsWhitePiece(piece);
            TextBlock txt = new TextBlock
            {
                Text = piece,
                FontSize = 22,
                Margin = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = isWhite ? Brushes.White : Brushes.Black
            };

            if (isWhite)
                WhiteCapturedPanel.Children.Add(txt);
            else
                BlackCapturedPanel.Children.Add(txt);
        }
    }
}