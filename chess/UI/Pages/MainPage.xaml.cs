using chess.Core;
using chess.Engine;
using chess.Enum;
using chess.Infrastructure.Services;
using chess.Infrastructure.StockfishEngine;
using chess.Models;
using chess.Services;
using chess.UI.Controls;
using chess.UI.Effects;
using chess.ViewModels;
using ChessDotNet;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace chess
{
    public partial class MainPage : Page
    {
        #region Game Core & Rules
        private readonly ChessRules game;
        private readonly MainViewModel _viewModel;
        private double _lastEvalPercent = 0.5;
        #endregion

        #region UI & Visual Controls
        private readonly BoardUI boardUI;
        private readonly Crosshair crosshairControl;
        private readonly BoardOverlay boardOverlay;
        private readonly EvaluationBar evaluationBar;
        private bool _isDraggingChessPiece = false;
        private bool isCheckAnimationActive = false;
        private bool isCheckMateAnimationActive = false;
        #endregion

        #region AI & Stockfish Engines
        private readonly ChessAiEngine Ai;
        private readonly StockfishEngine Analsisstockfish;
        private readonly StockfishEngine Playingstockfish;
        private readonly StockfishEngine Calculate;
        private readonly AIService AIService;
        #endregion

        #region Timers
        private readonly DispatcherTimer Game_Loop;
        private readonly DispatcherTimer gameClock;
        #endregion

        private bool isCapture = false;
        private readonly ChessHistoryManager historyManager;
        private readonly ChessHistoryManager historyManagerEvents;
        private bool a7a = false;
        private Player a7ad;

        public MainPage(int Minutes, int boardNumber, bool isOnlineGame, AILevel Ailevel = AILevel.None, HubConnection? hubConnection = null,
            string? roomCode = null,
            string myColor = "", bool isCoach = false, bool isFreind = false)
        {
            #region Components & Dependencies Initialization
            InitializeComponent();
            SoundService.Initialize();

            historyManager = new();
            historyManagerEvents = new();
            SetEvalBar(0.5);

            boardOverlay = new();
            evaluationBar = new();

            bool isComputer = isCoach || Ailevel != AILevel.None;
            boardUI = new(ChessCanvas, boardNumber, myColor, isComputer, historyManager, isFreind);
            game = new(new ChessGame(), historyManagerEvents);
            boardUI.SetGame(game);
            crosshairControl = new(ChessCanvas);

            Game_Loop = CreateGameLoop();
            gameClock = CreateGameClock();

            _viewModel = new MainViewModel(
                minutes: Minutes,
                isOnlineGame: isOnlineGame,
                aiLevel: Ailevel,
                hubConnection: hubConnection,
                roomCode: roomCode,
                myColor: myColor,
                isCoach: isCoach,
                isFriend: isFreind,
                dispatch: action => Dispatcher.Invoke(action),
                applyNetworkMove: (from, to) =>
                {
                    boardUI.TryMove(from, to, "", false);
                },
                executeUndo: ExecuteUndo,
                executeRedo: ExecuteRedo,
                requestAiHintAsync: RequestAiHintAsync,
                canUndo: () => historyManager.CanUndo,
                stopTimers: StopGame,
                stopClock: () => gameClock.Stop(),
                navigateToStart: CloseWindowAndStart,
                confirmQuit: (message, title) =>
                {
                    return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
                },
                showInfo: message =>
                {
                    MessageBox.Show(message);
                },
                showWarning: (message, title) =>
                {
                    MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
                });

            DataContext = _viewModel;

            string baseDirectory = AppContext.BaseDirectory;
            string stockfishPath = System.IO.Path.Combine(
                baseDirectory,
                "Infrastructure",
                "StockfishEngine",
                "Engines",
                "stockfish.exe"
            );

            Playingstockfish = new(stockfishPath);
            Analsisstockfish = new(stockfishPath);
            Calculate = new(stockfishPath);

            Ai = new(boardUI, Player.Black);
            AIService = new(Ai, Playingstockfish);
            #endregion

            #region Event Subscriptions & Listeners
            boardUI.MoveResult += BoardUI_MoveResult;
            boardUI.Calculate += Calaculate_Eval;
            game.OnCheckDetected += Board_OnCheck;
            game.OnCheckmateDetected += Board_OnCheckmate;
            game.OnCheckCleared += Board_OnCheckCleared;

            boardUI.IsEatMove += BoardUI_IsEatMove;
            boardUI.MoveAi += BoardUI_MoveAi;

            _viewModel.SetupOnlineListeners();

            this.Loaded += (s, e) =>
            {
                var window = Window.GetWindow(this);
                if (window != null)
                {
                    window.MouseDown -= MainWindow_MouseDown;
                    window.KeyDown -= MainWindow_KeyDown;
                    window.MouseDown += MainWindow_MouseDown;
                    window.KeyDown += MainWindow_KeyDown;
                }
            };

            this.Unloaded += async (s, e) =>
            {
                var window = Window.GetWindow(this);
                if (window != null)
                {
                    window.MouseDown -= MainWindow_MouseDown;
                    window.KeyDown -= MainWindow_KeyDown;
                }

                try
                {
                    Playingstockfish?.Dispose();
                    Analsisstockfish?.Dispose();
                    AIService?.Dispose();
                    Game_Loop?.Stop();
                    gameClock?.Stop();
                    await _viewModel.CleanupOnlineConnectionAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error during cleanup: {ex.Message}");
                }
            };
            #endregion

            #region Timers & Game Startup
            Game_Loop.Start();
            gameClock.Start();
            #endregion
        }

        #region Online & Drawing Public Hooks
        public async void SendMoveToOpponent(string from, string to, string? promotion = null)
        {
            await _viewModel.SendMoveToOpponentAsync(from, to, promotion);
        }

        public void DrawArrow(string fromSquare, string toSquare)
        {
            Point startPos = ChessCoordinates.SquareToCanvasPixels(fromSquare);
            Point endPos = ChessCoordinates.SquareToCanvasPixels(toSquare);

            boardOverlay.SetArrowStart(startPos);

            Line newLine = boardOverlay.CreateLine();
            if (newLine != null)
            {
                boardOverlay.SetCurrentArrow(newLine);
                OverlayCanvas.Children.Add(newLine);

                boardOverlay.UpdateLine(endPos);

                DrawArrowHead();
                boardOverlay.Restart();
            }
        }
        #endregion

        private void BoardUI_IsEatMove(string obj)
        {
            SoundService.Play("capture.wav");
            isCapture = true;
            _viewModel.OnPieceCaptured(obj);
        }

        private void BoardUI_MoveAi(bool obj)
        {
            if (!isCapture)
            {
                SoundService.Play("move.wav");
            }

            isCapture = false;

            string fen = game.GetCurrentFen();
            UpdateEvalBar(fen);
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
            _viewModel.OnCheckmate(game.CurrentPlayer());
        }

        private DispatcherTimer CreateGameLoop()
        {
            var loop = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(40)
            };
            loop.Tick += Game_Loop_Tick;
            return loop;
        }

        private DispatcherTimer CreateGameClock()
        {
            var clock = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            clock.Tick += GameClock_Tick;
            return clock;
        }

        private async Task RequestAiHintAsync()
        {
            OverlayCanvas.Children.Clear();

            string fen = game.GetCurrentFen();
            string bestmove = await AIService.GetMoveAsync(fen, AILevel.Grandmaster);

            if (bestmove == "GAME_OVER" || string.IsNullOrEmpty(bestmove))
            {
                return;
            }

            string from = bestmove.Substring(0, 2);
            string to = bestmove.Substring(2, 2);
            DrawArrow(from, to);
        }

        private async void BoardUI_MoveResult(bool isMoveSuccessful)
        {
            if (isMoveSuccessful)
            {
                if (!isCapture)
                {
                    SoundService.Play("move.wav");
                }

                isCapture = false;

                if (_viewModel.AiLevel != AILevel.None)
                {
                    string fen = game.GetCurrentFen();
                    UpdateEvalBar(fen);

                    int thinkingTimeMs = 2000;
                    await Task.Delay(thinkingTimeMs);

                    AiPlay(_viewModel.AiLevel);
                }

                if (_viewModel.IsCoach)
                {
                    string fen = game.GetCurrentFen();
                    UpdateEvalBar(fen);

                    AiPlay(AILevel.AiCoach);
                }

                HandleDraw();

                if (_viewModel.IsOnlineGame && !_viewModel.IsReceivingNetworkMove)
                {
                    string from = boardUI.LastMoveFrom;
                    string to = boardUI.LastMoveTo;

                    if (!string.IsNullOrEmpty(from) && !string.IsNullOrEmpty(to))
                    {
                        await _viewModel.SendMoveToOpponentAsync(from, to, null);
                    }
                }
            }
        }

        private async void Calaculate_Eval(string fenBefor, string fenAfter, string move)
        {
            if (_viewModel.AiLevel == AILevel.None && !_viewModel.IsCoach)
            {
                return;
            }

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
            StockfishAnalysis analysis = await Analsisstockfish.AnalyzePositionAsync(fen, depth: 16);
            SetEvalBar(evaluationBar.UpdateEvalBarFromStockfish(analysis));
        }

        private void Game_Loop_Tick(object? sender, EventArgs e)
        {
            crosshairControl.HideCrosshair();

            if (a7a)
            {
                string? square = boardUI.GetKingSquare(a7ad);
                if (!string.IsNullOrEmpty(square))
                {
                    crosshairControl.MovementCrosshair(square);
                }
            }

            if (isCheckAnimationActive)
            {
                string? square = boardUI.GetKingSquare(game.CurrentPlayer());
                if (!string.IsNullOrEmpty(square))
                {
                    crosshairControl.MovementCrosshair(square);
                }
            }

            if (isCheckMateAnimationActive)
            {
                string? square = boardUI.GetKingSquare(game.CurrentPlayer());
                if (!string.IsNullOrEmpty(square))
                {
                    crosshairControl.MovementCrosshair(square);
                    crosshairControl.MovementArrow(square);
                }
                gameClock.Stop();
                _viewModel.IsGameStopped = true;
            }

            _viewModel.CheckAndHandleTimeOver();
        }

        private async void AiPlay(AILevel aiLevel)
        {
            if (aiLevel == AILevel.None)
            {
                return;
            }

            Player currentPlayer = game.CurrentPlayer();

            if (currentPlayer == Player.Black)
            {
                string fen = game.GetCurrentFen();
                string bestmove = await AIService.GetMoveAsync(fen, aiLevel);

                if (string.IsNullOrEmpty(bestmove) || bestmove.Length < 4 || bestmove.Contains("none"))
                {
                    return;
                }

                string from = bestmove.Substring(0, 2);
                string to = bestmove.Substring(2, 2);

                boardUI.TryMove(from, to, "", false);
            }
        }

        private void GameClock_Tick(object? sender, EventArgs e)
        {
            _viewModel.OnClockTick(game.CurrentPlayer());
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void MainWindow_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource != OverlayCanvas &&
                !(e.OriginalSource is FrameworkContentElement) &&
                !OverlayCanvas.IsAncestorOf(e.OriginalSource as DependencyObject))
            {
                return;
            }

            if (e.ChangedButton == MouseButton.Left && e.MouseDevice.LeftButton == MouseButtonState.Pressed)
            {
                _isDraggingChessPiece = true;
            }

            boardUI.Tile_Click(sender, e);

            if (e.MouseDevice.LeftButton == MouseButtonState.Pressed)
            {
                OverlayCanvas.Children.Clear();
            }
        }

        private void HandleDraw()
        {
            if (game.IsDraw())
            {
                _viewModel.OnDraw();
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

        private void Overlay_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.RightButton == MouseButtonState.Pressed)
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

        private void Overlay_MouseMove(object sender, MouseEventArgs e)
        {
            if (boardOverlay.GetArrowStart() != null && boardOverlay.GetCurrentArrow() != null)
            {
                Point pos = e.GetPosition(OverlayCanvas);
                boardOverlay.UpdateLine(pos);
            }
        }

        private void Overlay_MouseUp(object sender, MouseButtonEventArgs e)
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
            _lastEvalPercent = Math.Clamp(whitePercent, 0.0, 1.0);

            Dispatcher.Invoke(() =>
            {
                double totalHeight = EvalBarBackground.ActualHeight;
                if (totalHeight <= 0)
                {
                    return;
                }

                double targetHeight = totalHeight * _lastEvalPercent;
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

        private void EvalBarBackground_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            double totalHeight = EvalBarBackground.ActualHeight;
            if (totalHeight <= 0)
            {
                return;
            }

            WhiteEvalPart.BeginAnimation(Border.HeightProperty, null);
            WhiteEvalPart.Height = totalHeight * _lastEvalPercent;
        }

        private void ExecuteUndo()
        {
            a7a = false;

            move? oldMove = historyManager.PopUndo();

            if (oldMove == null)
            {
                return;
            }

            boardUI.MovePieceUI(oldMove.To, oldMove.From);

            if (oldMove.IsCapture && !string.IsNullOrEmpty(oldMove.CapturedPiece))
            {
                var (row, col) = ChessCoordinates.FromSquare(oldMove.PlacePiece);
                boardUI.SetPieceAt(row, col, oldMove.CapturedPiece);
            }

            boardUI.currentPlayer = (boardUI.currentPlayer == Player.White) ? Player.Black : Player.White;

            Dispatcher.InvokeAsync(() =>
            {
                move? currentMove = historyManager.PeekUndo();

                if (currentMove != null)
                {
                    if (currentMove.IsCheck)
                    {
                        a7a = true;
                        a7ad = currentMove.King;
                    }
                }
            }, DispatcherPriority.Render);
        }

        private void ExecuteRedo()
        {
            a7a = false;

            move? oldMove = historyManager.PopRedo();

            if (oldMove == null)
            {
                return;
            }

            boardUI.MovePieceUI(oldMove.From, oldMove.To);

            boardUI.currentPlayer = (boardUI.currentPlayer == Player.White) ? Player.Black : Player.White;

            Dispatcher.InvokeAsync(() =>
            {
                if (oldMove.IsCheck)
                {
                    a7a = true;
                    a7ad = oldMove.King;
                }
            }, DispatcherPriority.Render);
        }
    }
}
