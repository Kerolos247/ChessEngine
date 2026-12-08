using chess.Core;
using chess.Engine;
using chess.Enum;
using chess.Infrastructure.Services;
using chess.Infrastructure.StockfishEngine;
using chess.Models;
using chess.Services;
using chess.UI.Controls;
using chess.UI.Effects;
using ChessDotNet;
using Microsoft.AspNetCore.SignalR.Client;
using System.Diagnostics;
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
        private readonly ChessRules game;
        List<move> movesList = new List<move>();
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
        bool IsCoach = false;
        private AILevel Ailevel;
        #endregion
        #region Timers & Time Management
        private DispatcherTimer Game_Loop;
        private DispatcherTimer gameClock;
        private readonly TimeManagement timeMangment;
        #endregion
        #region Online & Networking
        private readonly bool IsOnlineGame = false;
        private readonly HubConnection? _hubConnection;
        private readonly string? _roomCode;
        private readonly string _myColor = "";
        private bool _isReceivingNetworkMove = false;
        #endregion

        bool Isfreind = false;
        bool isComputer=false;

        bool isCapture = false;

        ChessHistoryManager historyManager;

        ChessHistoryManager historyManagerEvents;

        bool a7a = false;
        Player a7ad;
        bool gamestop=false;
        private bool _isMatchSavedToBackend = false;
        public MainPage(int Minutes,int boardNumber,bool isOnlineGame,AILevel Ailevel = AILevel.None,HubConnection? hubConnection = null,
            string? roomCode = null,
            string myColor = "",bool isCoach = false,bool isFreind = false)
        {
            #region Components & Dependencies Initialization
            InitializeComponent();
            SoundService.Initialize();
            this.Ailevel = Ailevel;
            this.IsOnlineGame = isOnlineGame;
            historyManager = new ();
            historyManagerEvents = new ();
            SetEvalBar(0.5);

            this.Isfreind = isFreind;
            this._hubConnection = hubConnection;
            this._roomCode = roomCode;
            this._myColor = myColor;

            boardOverlay = new();
            evaluationBar = new();
            timeMangment = new(Minutes);

            if(isCoach||Ailevel!=AILevel.None)
            {
                isComputer = true;
            }

            boardUI = new(ChessCanvas,boardNumber, _myColor, isComputer, historyManager, Isfreind);

            game = new(new ChessGame(), historyManagerEvents);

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

            this.IsCoach = isCoach;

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

            if (this.IsOnlineGame && _hubConnection != null)
            {
                SetupOnlineListeners();
            }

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

            this.Unloaded += (s, e) =>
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
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error during cleanup: {ex.Message}");
                }
            };
            #endregion
            #region Timers & Game Startup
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

                        boardUI.TryMove(move.From, move.To,"", false);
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
                    SaveMatchToBackend("Win");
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
            AddCapturedPiece(obj);
        }
        private void BoardUI_MoveAi(bool obj)
        {

            if (!isCapture)
                SoundService.Play("move.wav");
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

            Player checkmatedPlayer = game.CurrentPlayer();
            bool userPlayedBlack = IsOnlineGame && _myColor.Equals("Black", StringComparison.OrdinalIgnoreCase);

            string result;
            if (userPlayedBlack)
            {
                result = (checkmatedPlayer == Player.White) ? "Win" : "Loss";
            }
            else
            {
                result = (checkmatedPlayer == Player.Black) ? "Win" : "Loss";
            }

            SaveMatchToBackend(result);
        }

        private string GetCurrentMatchModeName()
        {
            if (IsOnlineGame)
                return "Online";
            if (isComputer)
                return "VS_AI";
            return "OfflineWithFriend";
        }

        private async void SaveMatchToBackend(string result)
        {
            if (_isMatchSavedToBackend)
                return;

            _isMatchSavedToBackend = true;
            string mode = GetCurrentMatchModeName();
            await BackendService.Instance.RecordMatchAsync(result, mode);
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
                if (!_isMatchSavedToBackend && historyManager.CanUndo)
                {
                    SaveMatchToBackend("Loss");
                }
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
                    SoundService.Play("move.wav");

                isCapture = false;

                if (Ailevel!= AILevel.None)
                {

                    string fen = game.GetCurrentFen();
                    UpdateEvalBar(fen);

                    int thinkingTimeMs = 2000;
                    await Task.Delay(thinkingTimeMs);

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
            StockfishAnalysis analysis = await Analsisstockfish.AnalyzePositionAsync(fen, depth: 16);
            SetEvalBar(evaluationBar.UpdateEvalBarFromStockfish(analysis));
        }

        private async void Game_Loop_Tick(object? sender, EventArgs e)
        {
            crosshairControl.HideCrosshair();

            if (a7a)
            {
                string? square = boardUI.GetKingSquare(a7ad);
                crosshairControl.MovementCrosshair(square);
            }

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
                gamestop = true;
            }

            if (timeMangment.IsTimeOver())
            {
                StopGame();
                Player? winner = timeMangment.GetWinner();
                bool userPlayedBlack = IsOnlineGame && _myColor.Equals("Black", StringComparison.OrdinalIgnoreCase);
                string matchResult = (userPlayedBlack ? (winner == Player.Black) : (winner == Player.White)) ? "Win" : "Loss";
                SaveMatchToBackend(matchResult);

                if (winner == Player.Black)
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
                boardUI.TryMove(from, to,"", false);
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
                SaveMatchToBackend("Draw");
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
            _lastEvalPercent = Math.Clamp(whitePercent, 0.0, 1.0);

            Dispatcher.Invoke(() =>
            {
                double totalHeight = EvalBarBackground.ActualHeight;
                if (totalHeight <= 0) return;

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
            if (totalHeight <= 0) return;

            WhiteEvalPart.BeginAnimation(Border.HeightProperty, null);
            WhiteEvalPart.Height = totalHeight * _lastEvalPercent;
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
        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            if (gamestop)
                return;

            a7a = false;

            move? oldMove = historyManager.PopUndo();

            if (oldMove == null)
                return;

            boardUI.MovePieceUI(oldMove.To, oldMove.From);

            if (oldMove.IsCapture)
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
            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        private void Redo_Click(object sender, RoutedEventArgs e)
        {
            if (gamestop)
                return;

            a7a = false;

            move? oldMove = historyManager.PopRedo();

            if (oldMove == null)
                return;

            boardUI.MovePieceUI(oldMove.From, oldMove.To);

            boardUI.currentPlayer = (boardUI.currentPlayer == Player.White) ? Player.Black : Player.White;

            Dispatcher.InvokeAsync(() =>
            {
                if (oldMove.IsCheck)
                {
                    a7a = true;
                    a7ad = oldMove.King;
                }

            }, System.Windows.Threading.DispatcherPriority.Render);
        }
    }
}

