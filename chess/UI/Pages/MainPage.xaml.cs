using chess.Core;
using chess.Engine;
using chess.Enum;
using chess.Infrastructure.StockfishEngine;
using chess.Models;
using chess.Services;
using chess.UI.Controls;
using chess.UI.Effects;
using ChessDotNet;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace chess
{
    public partial class MainPage : Page
    {
        #region Game Core & Rules
        // Core game rules and move history list
        private readonly ChessRules game;
        List<move> movesList = new List<move>();
        #endregion
        #region UI & Visual Controls
        // UI components, board visuals, crosshair, evaluation bar, and interaction state
        private readonly BoardUI boardUI;
        private readonly Crosshair crosshairControl;
        private readonly BoardOverlay boardOverlay;
        private readonly EvaluationBar evaluationBar;
        private bool _isDraggingChessPiece = false;
        private bool isCheckAnimationActive = false;
        private bool isCheckMateAnimationActive = false;
        #endregion
        #region AI & Stockfish Engines
        // AI engines, analysis instances, and difficulty settings
        private readonly ChessAiEngine Ai;
        private readonly StockfishEngine Analsisstockfish;
        private readonly StockfishEngine Playingstockfish;
        private readonly StockfishEngine Calculate;
        private readonly AIService AIService;
        bool IsCoach = false;
        private AILevel Ailevel;
        #endregion
        #region Timers & Time Management
        // Timers for the game loop, match clock, and time management
        private DispatcherTimer Game_Loop;
        private DispatcherTimer gameClock;
        private readonly TimeManagement timeMangment;
        #endregion
        #region Online & Networking
        // Online state, SignalR connection, room details, and player color
        private readonly bool IsOnlineGame = false;
        private readonly HubConnection? _hubConnection;
        private readonly string? _roomCode;
        private readonly string _myColor = "";
        // Flag to check if the current move is coming from the network to prevent infinite loops
        private bool _isReceivingNetworkMove = false;
        #endregion

        bool Isfreind = false;

        public MainPage(int Minutes,int boardNumber,bool isOnlineGame,AILevel Ailevel = AILevel.None,HubConnection? hubConnection = null,
            string? roomCode = null,
            string myColor = "",bool isCoach = false,bool isFreind = false)
        {
            #region Components & Dependencies Initialization
            InitializeComponent();

            // Assigning parameters to internal fields
            this.Ailevel = Ailevel;
            this.IsOnlineGame = isOnlineGame;

            this.Isfreind = isFreind;
            // Online Injection
            this._hubConnection = hubConnection;
            this._roomCode = roomCode;
            this._myColor = myColor;


            // Instantiate UI elements and core game mechanics
            boardOverlay = new();
            evaluationBar = new();
            timeMangment = new(Minutes);


            boardUI = new(ChessCanvas,boardNumber, _myColor);

            game = new(new ChessGame());

            boardUI.SetGame(game);


            crosshairControl = new(ChessCanvas);




            if(!isCoach)
            {
                HintAiButton.Visibility = Visibility.Collapsed;
            }
            if (IsOnlineGame || this.Isfreind)
            {
                EvalBarGrid.Visibility = Visibility.Collapsed;
            }
           
            if (!IsOnlineGame)
            {
                LiveMatchBadge.Visibility = Visibility.Collapsed;

            }

            #endregion
            #region Stockfish & AI Engines Setup
            // Path to Stockfish executable
            string stockfishPath = @"C:\Users\kero\Downloads\stockfish-windows-x86-64-avx2\stockfish\stockfish-windows-x86-64-avx2.exe";

            // Initialize Stockfish instances and AI services
            Playingstockfish = new(stockfishPath);
            Analsisstockfish = new(stockfishPath);
            Calculate = new(stockfishPath);

            Ai = new(boardUI, Player.Black);

            this.IsCoach = isCoach;
            

            AIService = new(Ai, Playingstockfish);
            #endregion
            #region Event Subscriptions & Listeners
            // Subscribe to UI and board events
            boardUI.MoveResult += BoardUI_MoveResult;
            boardUI.Calculate += Calaculate_Eval;
            game.OnCheckDetected += Board_OnCheck;
            game.OnCheckmateDetected += Board_OnCheckmate;
            game.OnCheckCleared += Board_OnCheckCleared;

            boardUI.IsEatMove += BoardUI_IsEatMove;

            // Register Online Listeners if it's an online game
            if (this.IsOnlineGame && _hubConnection != null)
            {
                SetupOnlineListeners();
            }

            // Window Lifecycle Events (Loaded / Unloaded)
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
            #endregion
            #region Timers & Game Startup
            // Initialize and start game loops and clocks
            SetupGameLoop();
            SetupGameClock();
            InitializeTimersUI();
            #endregion
        }

        #region Online SignalR Methods

        private void SetupOnlineListeners()
        {
            if (_hubConnection == null) return;

           
            _hubConnection.On<ChessMoveDto>("ReceiveMove", (move) =>
            {
                Dispatcher.Invoke(() =>
                {
                    if (move == null) return;

                   
                    _isReceivingNetworkMove = true;

                    try
                    {
                       
                        boardUI.TryMove(move.From, move.To,"");
                    }
                    finally
                    {
                       
                        _isReceivingNetworkMove = false;
                    }
                });
            });

          
            _hubConnection.On("PlayerDisconnected", () =>
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show("Opponent disconnected!", "Game Over", MessageBoxButton.OK, MessageBoxImage.Warning);
                });
            });
        }

        public async void SendMoveToOpponent(string from, string to, string? promotion = null)
        {
            if (IsOnlineGame && _hubConnection != null && !string.IsNullOrEmpty(_roomCode))
            {
                try
                {
                    var moveDto = new ChessMoveDto(_roomCode, from, to, promotion);
                    await _hubConnection.InvokeAsync("SendMove", moveDto);
                    Debug.WriteLine($"[SIGNALR SENT] Room: {_roomCode} | From: {from} -> To: {to}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[SIGNALR ERROR] Failed to send move: {ex.Message}");
                }
            }
        }
        public void DrawArrow(string fromSquare, string toSquare)
        {
            // 1. تحويل المربعات النصية (مثل "e2" و "e4") إلى نقاط بكسل باستخدام كودك بعد التعديل
            Point startPos = ChessCoordinates.SquareToCanvasPixels(fromSquare);
            Point endPos = ChessCoordinates.SquareToCanvasPixels(toSquare);

            // 2. تعيين نقطة بداية السهم
            boardOverlay.SetArrowStart(startPos);

            // 3. إنشاء الخط وضخه في الـ Canvas
            Line newLine = boardOverlay.CreateLine();
            if (newLine != null)
            {
                boardOverlay.SetCurrentArrow(newLine);
                OverlayCanvas.Children.Add(newLine);

                // 4. مد الخط إلى المربع المستهدف
                boardOverlay.UpdateLine(endPos);

                // 5. رسم رأس السهم وإنهاء العملية تماماً كأنك رسمته بالماوس
                DrawArrowHead();
                boardOverlay.Restart();
            }
        }

        #endregion

        private void BoardUI_IsEatMove(string obj)
        {
            AddCapturedPiece(obj);
        }
        private void Board_OnCheck()
        {
            isCheckAnimationActive = true;
        }
        private void Board_OnCheckCleared()
        {
            isCheckAnimationActive = false;
            isCheckMateAnimationActive = false;
            crosshairControl.HideCrosshair();
        }

       
        private void Board_OnCheckmate()
        {
            isCheckMateAnimationActive = true;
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



        private async void HintAi_Click(object sender, RoutedEventArgs e)
        {
            OverlayCanvas.Children.Clear();

            string fen = game.GetCurrentFen();
            string bestmove = await AIService.GetMoveAsync(fen,AILevel.Grandmaster);

            if (bestmove == "GAME_OVER" || string.IsNullOrEmpty(bestmove))
            {
                MessageBox.Show("a7a Yasta");
                return;
            }


            string from = bestmove.Substring(0, 2);
            string to = bestmove.Substring(2, 2);
            DrawArrow(from, to);



        }
        private void BoardUI_MoveResult(bool isMoveSuccessful)
        {
            if (isMoveSuccessful)
            {
                if(Ailevel!= AILevel.None)
                {

                    string fen = game.GetCurrentFen();
                    UpdateEvalBar(fen);
                    AiPlay(Ailevel);
                }
                if(IsCoach)
                {
                    string fen = game.GetCurrentFen();
                    UpdateEvalBar(fen);
                    AiPlay(AILevel.AiCoach);
                }
                HandleDraw();
                if(IsOnlineGame && !_isReceivingNetworkMove)
                {
                    string from = boardUI.LastMoveFrom;
                    string to = boardUI.LastMoveTo;

                    if (!string.IsNullOrEmpty(from) && !string.IsNullOrEmpty(to))
                    {
                      
                        SendMoveToOpponent(from, to, null);
                    }
                }
            }
        }

        private async void Calaculate_Eval(string fenBefor, string fenAfter, string move)
        {
            if (Ailevel == AILevel.None && !IsCoach)
                return;


            try
            {

                string report = await Calculate.GetMoveTacticsAsync(fenBefor, move, fenAfter);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error during calculating tactics: {ex.Message}");
            }
        }

        private async void UpdateEvalBar(string fen)
        {
            StockfishAnalysis analysis = await Analsisstockfish.AnalyzePositionAsync(fen, moveTimeMs: 300);
            SetEvalBar(evaluationBar.UpdateEvalBarFromStockfish(analysis));
        }
        

        private async void Game_Loop_Tick(object? sender, EventArgs e)
        {
            crosshairControl.HideCrosshair();
            if (isCheckAnimationActive)
            {
                string? square = boardUI.GetKingSquare(game.CurrentPlayer());
                crosshairControl.MovementCrosshair(square);
            }
            if(isCheckMateAnimationActive)
            {
                string? square = boardUI.GetKingSquare(game.CurrentPlayer());
                crosshairControl.MovementCrosshair(square);
                crosshairControl.MovementArrow(square);
                gameClock.Stop();
            }
          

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
            if (Ailevel == AILevel.None)
                return;

            Player CurrentPlayer = game.CurrentPlayer();

            if (CurrentPlayer == Player.Black)
            {
                string fen = game.GetCurrentFen();
                string bestmove = await AIService.GetMoveAsync(fen, Ailevel);

                if (string.IsNullOrEmpty(bestmove) || bestmove.Length < 4 || bestmove.Contains("none"))
                {
                    return;
                }

                string from = bestmove.Substring(0, 2);
                string to = bestmove.Substring(2, 2);

                string fenafter = game.GetCurrentFen();
                boardUI.TryMove(from, to,"");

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
        private void HandleDraw()
        {
            if (game.IsDraw())
            {
                gameClock.Stop();
                MessageBox.Show("The game is a draw!");
                return;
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

        private void SetEvalBar(double whitePercent)
        {
            Dispatcher.Invoke(() =>
            {
                double totalHeight = EvalBarBackground.ActualHeight;
                if (totalHeight <= 0) totalHeight = 512;

                double targetHeight = totalHeight * whitePercent;
                targetHeight = Math.Max(0, Math.Min(totalHeight, targetHeight));

                double currentHeight = WhiteEvalPart.ActualHeight;

                WhiteEvalPart.BeginAnimation(Border.HeightProperty, null);
                WhiteEvalPart.Height = currentHeight;

                DoubleAnimation heightAnimation = new DoubleAnimation
                {
                    From = currentHeight,
                    To = targetHeight,
                    Duration = TimeSpan.FromMilliseconds(600),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };

                WhiteEvalPart.BeginAnimation(Border.HeightProperty, heightAnimation);
            });
        }

        private void AddCapturedPiece(string piece)
        {
            bool isWhite = ChessUtils.IsWhitePiece(piece);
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