using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ChessDotNet;
using chess.Core;
using chess.Infrastructure.Services;
using chess.Models;
using chess.Services;
using chess.UI.Controls;
using chess.UI.Helpers;

namespace chess.UI.Pages
{
    public partial class PuzzlePage : Page
    {
        private const int TileSize = 60;
        private readonly Rectangle[,] _tiles = new Rectangle[8, 8];
        private readonly TextBlock[,] _pieces = new TextBlock[8, 8];
        private readonly BoardThemeRenderer _themeRenderer;
        private readonly PieceDisplayManager _pieceManager;
        private readonly BoardSelectionVisualizer _selectionVisualizer;
        private readonly BoardOverlay _boardOverlay = new BoardOverlay();

        private bool _isDraggingChessPiece = false;

        private ChessGame _game = new ChessGame();
        private Guid _currentPuzzleId;
        private List<string> _solutionMoves = new List<string>();
        private int _currentMoveIndex = 0;
        private bool _isPuzzleSolved = false;
        private bool _isAutoPlayingMove = false;
        private Player _playerColor = Player.White;

        public PuzzlePage()
        {
            InitializeComponent();
            SoundService.Initialize();

            _themeRenderer = new BoardThemeRenderer(ChessCanvas);
            _pieceManager = new PieceDisplayManager(_pieces, ChessCanvas);
            _selectionVisualizer = new BoardSelectionVisualizer(_tiles);

            _themeRenderer.Render(1, _tiles, _pieces, Tile_Click);

            Loaded += PuzzlePage_Loaded;
            Unloaded += PuzzlePage_Unloaded;
        }

        private async void PuzzlePage_Loaded(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window != null)
            {
                window.MouseDown -= MainWindow_MouseDown;
                window.MouseDown += MainWindow_MouseDown;
            }

            await LoadNewPuzzleAsync();
        }

        private void PuzzlePage_Unloaded(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window != null)
            {
                window.MouseDown -= MainWindow_MouseDown;
            }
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

            Tile_Click(sender, e);

            if (e.MouseDevice.LeftButton == MouseButtonState.Pressed)
            {
                OverlayCanvas.Children.Clear();
            }
        }

        private void Overlay_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.RightButton == MouseButtonState.Pressed)
            {
                Point pos = e.GetPosition(OverlayCanvas);
                _boardOverlay.SetArrowStart(pos);
                Line newLine = _boardOverlay.CreateLine();
                if (newLine != null)
                {
                    _boardOverlay.SetCurrentArrow(newLine);
                    OverlayCanvas.Children.Add(newLine);
                }
            }
        }

        private void Overlay_MouseMove(object sender, MouseEventArgs e)
        {
            if (_boardOverlay.GetArrowStart() != null && _boardOverlay.GetCurrentArrow() != null)
            {
                Point pos = e.GetPosition(OverlayCanvas);
                _boardOverlay.UpdateLine(pos);
            }
        }

        private void Overlay_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left && _isDraggingChessPiece)
            {
                _isDraggingChessPiece = false;
                Tile_Click(sender, e);
                return;
            }

            var head = _boardOverlay.DrawArrowHead();
            if (head != null)
            {
                OverlayCanvas.Children.Add(head);
            }
            _boardOverlay.Restart();
        }

        private async Task LoadNewPuzzleAsync()
        {
            _isPuzzleSolved = false;
            _isAutoPlayingMove = true;
            _selectionVisualizer.ClearHighlights();
            _selectionVisualizer.SelectedSquare = "";
            OverlayCanvas.Children.Clear();

            SetBanner("LOADING", "Fetching an unsolved puzzle from server...", "#FF6C63FF");

            var puzzle = await BackendService.Instance.GetRandomUnsolvedPuzzleAsync();
            if (puzzle == null)
            {
                SetBanner("NO PUZZLES", "Could not load an unsolved puzzle. Ensure you are logged in and the backend is running.", "#FFFF5555");
                _isAutoPlayingMove = false;
                return;
            }

            _currentPuzzleId = puzzle.PuzzleId;
            PuzzleIdText.Text = $"Puzzle #{puzzle.PuzzleId.ToString()[..8].ToUpperInvariant()}";

            _solutionMoves = puzzle.SolutionMoves
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            _currentMoveIndex = 0;

            _game = new ChessGame(puzzle.FenBoardState);
            RenderBoardFromFen(puzzle.FenBoardState);

            if (_solutionMoves.Count >= 2)
            {
                SetBanner("OPPONENT MOVING...", "Watch the opponent's setup move...", "#FFFFB74D");
                await Task.Delay(550);
                ExecuteUciMoveOnBoard(_solutionMoves[0]);
                _currentMoveIndex = 1;
            }

            _playerColor = _game.WhoseTurn;
            string colorName = _playerColor == Player.White ? "WHITE" : "BLACK";
            TurnIndicatorText.Text = $"Play as {colorName} — Find best move";
            UpdateProgressText();
            SetBanner("YOUR TURN", $"You are playing {colorName}. Click or drag your piece to make the winning move!", "#FF6C63FF");

            _isAutoPlayingMove = false;
        }

        private void RenderBoardFromFen(string fen)
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    _pieceManager.SetPieceAt(r, c, "");
                }
            }

            string placement = fen.Split(' ')[0];
            string[] ranks = placement.Split('/');

            for (int r = 0; r < 8 && r < ranks.Length; r++)
            {
                int c = 0;
                foreach (char ch in ranks[r])
                {
                    if (char.IsDigit(ch))
                    {
                        c += ch - '0';
                    }
                    else
                    {
                        if (c < 8)
                        {
                            string symbol = FenCharToSymbol(ch);
                            _pieceManager.SetPieceAt(r, c, symbol);
                        }
                        c++;
                    }
                }
            }
        }

        private static string FenCharToSymbol(char fenChar)
        {
            return fenChar switch
            {
                'P' => "♙",
                'N' => "♘",
                'B' => "♗",
                'R' => "♖",
                'Q' => "♕",
                'K' => "♔",
                'p' => "♟",
                'n' => "♞",
                'b' => "♝",
                'r' => "♜",
                'q' => "♛",
                'k' => "♚",
                _ => ""
            };
        }

        public async void Tile_Click(object sender, MouseButtonEventArgs e)
        {
            if (_isPuzzleSolved || _isAutoPlayingMove || _solutionMoves.Count == 0)
                return;

            Point pos = e.GetPosition(ChessCanvas);
            int col = (int)(pos.X / TileSize);
            int row = (int)(pos.Y / TileSize);

            if (row < 0 || row >= 8 || col < 0 || col >= 8)
                return;

            string clickedSquare = ChessCoordinates.ToSquare(row, col);

            if (string.IsNullOrEmpty(_selectionVisualizer.SelectedSquare))
            {
                string pieceAtSquare = _pieceManager.GetPieceAt(row, col)?.Symbol ?? "";
                if (string.IsNullOrEmpty(pieceAtSquare))
                    return;

                bool isWhitePiece = ChessUtils.IsWhitePiece(pieceAtSquare);
                if ((_playerColor == Player.White && !isWhitePiece) ||
                    (_playerColor == Player.Black && isWhitePiece))
                {
                    return;
                }

                _selectionVisualizer.SelectedSquare = clickedSquare;
                _selectionVisualizer.Highlight(row, col, true);
            }
            else
            {
                string fromSquare = _selectionVisualizer.SelectedSquare;

                if (fromSquare == clickedSquare)
                    return;

                string pieceOnClicked = _pieceManager.GetPieceAt(row, col)?.Symbol ?? "";
                if (!string.IsNullOrEmpty(pieceOnClicked))
                {
                    bool isClickedWhite = ChessUtils.IsWhitePiece(pieceOnClicked);
                    if ((_playerColor == Player.White && isClickedWhite) ||
                        (_playerColor == Player.Black && !isClickedWhite))
                    {
                        _selectionVisualizer.ClearHighlights();
                        _selectionVisualizer.SelectedSquare = clickedSquare;
                        _selectionVisualizer.Highlight(row, col, true);
                        return;
                    }
                }

                _selectionVisualizer.ClearHighlights();
                _selectionVisualizer.SelectedSquare = "";

                await HandlePlayerAttemptAsync(fromSquare, clickedSquare);
            }
        }

        private async Task HandlePlayerAttemptAsync(string fromSquare, string toSquare)
        {
            if (_currentMoveIndex >= _solutionMoves.Count)
                return;

            string expectedMove = _solutionMoves[_currentMoveIndex].Trim().ToLowerInvariant();
            string attemptedBase = (fromSquare + toSquare).ToLowerInvariant();

            bool isCorrect = expectedMove.StartsWith(attemptedBase, StringComparison.OrdinalIgnoreCase) &&
                             (expectedMove.Length == 4 || expectedMove.Length == 5);

            if (!isCorrect)
            {
                SetBanner("✗ INCORRECT MOVE", $"'{fromSquare} → {toSquare}' is not the best move. Try again!", "#FFFF5555");
                return;
            }

            _isAutoPlayingMove = true;

            ExecuteUciMoveOnBoard(expectedMove);
            _currentMoveIndex++;
            UpdateProgressText();

            if (_currentMoveIndex >= _solutionMoves.Count)
            {
                await CompletePuzzleAsync();
                _isAutoPlayingMove = false;
                return;
            }

            SetBanner("✓ CORRECT MOVE!", "Great find! Opponent is responding...", "#FF4CAF50");
            await Task.Delay(500);

            string opponentReply = _solutionMoves[_currentMoveIndex];
            ExecuteUciMoveOnBoard(opponentReply);
            _currentMoveIndex++;
            UpdateProgressText();

            if (_currentMoveIndex >= _solutionMoves.Count)
            {
                await CompletePuzzleAsync();
            }
            else
            {
                SetBanner("YOUR TURN", "Keep going! Find the next winning move.", "#FF6C63FF");
            }

            _isAutoPlayingMove = false;
        }

        private void ExecuteUciMoveOnBoard(string uciMove)
        {
            if (string.IsNullOrWhiteSpace(uciMove) || uciMove.Length < 4)
                return;

            string from = uciMove.Substring(0, 2).ToLowerInvariant();
            string to = uciMove.Substring(2, 2).ToLowerInvariant();
            char? promotion = uciMove.Length >= 5 ? char.ToUpperInvariant(uciMove[4]) : null;

            var (fromRow, fromCol) = ChessCoordinates.FromSquare(from);
            var (toRow, toCol) = ChessCoordinates.FromSquare(to);
            string movingPieceSymbol = _pieceManager.GetPieceAt(fromRow, fromCol)?.Symbol ?? "";
            bool isCapture = !string.IsNullOrEmpty(_pieceManager.GetPieceAt(toRow, toCol)?.Symbol);

            try
            {
                var moveObj = new Move(from, to, _game.WhoseTurn, promotion);
                _game.MakeMove(moveObj, true);
            }
            catch
            {
            }

            _pieceManager.MovePieceUI(from, to);

            if (promotion.HasValue)
            {
                bool isWhite = ChessUtils.IsWhitePiece(movingPieceSymbol);
                string promoSymbol = promotion.Value switch
                {
                    'Q' => isWhite ? "♕" : "♛",
                    'R' => isWhite ? "♖" : "♜",
                    'B' => isWhite ? "♗" : "♝",
                    'N' => isWhite ? "♘" : "♞",
                    _ => isWhite ? "♕" : "♛"
                };
                _pieceManager.SetPieceAt(toRow, toCol, promoSymbol);
            }

            SoundService.Play(isCapture ? "capture.wav" : "move.wav");
        }

        private async Task CompletePuzzleAsync()
        {
            _isPuzzleSolved = true;
            SetBanner("🎉 PUZZLE SOLVED!", "Saving your progress to the server...", "#FF4CAF50");

            bool saved = await BackendService.Instance.MarkPuzzleAsSolvedAsync(_currentPuzzleId);
            if (saved)
            {
                SetBanner("🎉 PUZZLE SOLVED!", "Congratulations! This puzzle has been marked as solved in your profile. Click 'Load Next Puzzle' to continue!", "#FF4CAF50");
            }
            else
            {
                SetBanner("🎉 PUZZLE COMPLETED!", "Puzzle solved! (Could not sync to profile — check login status).", "#FFFFB74D");
            }
        }

        private void UpdateProgressText()
        {
            ProgressText.Text = $"Step {_currentMoveIndex} of {_solutionMoves.Count}";
        }

        private void SetBanner(string title, string message, string hexColor)
        {
            var brush = (Brush)new BrushConverter().ConvertFromString(hexColor)!;
            StatusTitleText.Text = title;
            StatusTitleText.Foreground = brush;
            StatusMessageText.Text = message;
            StatusBanner.BorderBrush = brush;
        }

        private void Hint_Click(object sender, RoutedEventArgs e)
        {
            if (_isPuzzleSolved || _currentMoveIndex >= _solutionMoves.Count)
                return;

            string nextMove = _solutionMoves[_currentMoveIndex];
            if (nextMove.Length >= 4)
            {
                string from = nextMove.Substring(0, 2);
                string to = nextMove.Substring(2, 2);
                var (row, col) = ChessCoordinates.FromSquare(from);
                _selectionVisualizer.ClearHighlights();
                _selectionVisualizer.Highlight(row, col, true);

                OverlayCanvas.Children.Clear();
                Point startPos = ChessCoordinates.SquareToCanvasPixels(from);
                Point endPos = ChessCoordinates.SquareToCanvasPixels(to);
                _boardOverlay.SetArrowStart(startPos);
                Line newLine = _boardOverlay.CreateLine();
                if (newLine != null)
                {
                    _boardOverlay.SetCurrentArrow(newLine);
                    OverlayCanvas.Children.Add(newLine);
                    _boardOverlay.UpdateLine(endPos);
                    var head = _boardOverlay.DrawArrowHead();
                    if (head != null)
                    {
                        OverlayCanvas.Children.Add(head);
                    }
                    _boardOverlay.Restart();
                }

                SetBanner("💡 HINT", $"Move the highlighted piece from {from.ToUpperInvariant()} to {to.ToUpperInvariant()}.", "#FFFFB74D");
            }
        }

        private async void LoadNextPuzzle_Click(object sender, RoutedEventArgs e)
        {
            await LoadNewPuzzleAsync();
        }

        private void BackToDashboard_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new UserDashboardPage());
        }
    }
}

