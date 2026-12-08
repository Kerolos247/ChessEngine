using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using ChessDotNet;
using chess.Core;
using chess.Infrastructure.Services;
using chess.UI.Controls;
using chess.UI.Helpers;
using chess.ViewModels;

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
        private readonly PuzzleViewModel _viewModel;

        private bool _isDraggingChessPiece = false;
        private ChessGame _game = new ChessGame();

        public PuzzlePage()
        {
            InitializeComponent();
            SoundService.Initialize();

            _themeRenderer = new BoardThemeRenderer(ChessCanvas);
            _pieceManager = new PieceDisplayManager(_pieces, ChessCanvas);
            _selectionVisualizer = new BoardSelectionVisualizer(_tiles);

            _themeRenderer.Render(1, _tiles, _pieces, Tile_Click);

            _viewModel = new PuzzleViewModel(
                resetBoardVisuals: ResetBoardVisuals,
                loadFenOnBoard: LoadFenOnBoard,
                executeUciMoveOnBoard: ExecuteUciMoveOnBoard,
                getBoardWhoseTurn: () => _game.WhoseTurn,
                drawHintOnBoard: DrawHintOnBoard,
                navigateToDashboard: () =>
                {
                    NavigationService?.Navigate(new UserDashboardPage());
                });

            DataContext = _viewModel;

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

            await _viewModel.LoadNextPuzzleAsync();
        }

        private void PuzzlePage_Unloaded(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window != null)
            {
                window.MouseDown -= MainWindow_MouseDown;
            }
        }

        private void ResetBoardVisuals()
        {
            _selectionVisualizer.ClearHighlights();
            _selectionVisualizer.SelectedSquare = "";
            OverlayCanvas.Children.Clear();
        }

        private void LoadFenOnBoard(string fen)
        {
            _game = new ChessGame(fen);
            RenderBoardFromFen(fen);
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
            if (!_viewModel.CanInteractWithBoard)
            {
                return;
            }

            Point pos = e.GetPosition(ChessCanvas);
            int col = (int)(pos.X / TileSize);
            int row = (int)(pos.Y / TileSize);

            if (row < 0 || row >= 8 || col < 0 || col >= 8)
            {
                return;
            }

            string clickedSquare = ChessCoordinates.ToSquare(row, col);

            if (string.IsNullOrEmpty(_selectionVisualizer.SelectedSquare))
            {
                string pieceAtSquare = _pieceManager.GetPieceAt(row, col)?.Symbol ?? "";
                if (string.IsNullOrEmpty(pieceAtSquare))
                {
                    return;
                }

                bool isWhitePiece = ChessUtils.IsWhitePiece(pieceAtSquare);
                if ((_viewModel.PlayerColor == Player.White && !isWhitePiece) ||
                    (_viewModel.PlayerColor == Player.Black && isWhitePiece))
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
                {
                    return;
                }

                string pieceOnClicked = _pieceManager.GetPieceAt(row, col)?.Symbol ?? "";
                if (!string.IsNullOrEmpty(pieceOnClicked))
                {
                    bool isClickedWhite = ChessUtils.IsWhitePiece(pieceOnClicked);
                    if ((_viewModel.PlayerColor == Player.White && isClickedWhite) ||
                        (_viewModel.PlayerColor == Player.Black && !isClickedWhite))
                    {
                        _selectionVisualizer.ClearHighlights();
                        _selectionVisualizer.SelectedSquare = clickedSquare;
                        _selectionVisualizer.Highlight(row, col, true);
                        return;
                    }
                }

                _selectionVisualizer.ClearHighlights();
                _selectionVisualizer.SelectedSquare = "";

                await _viewModel.HandlePlayerAttemptAsync(fromSquare, clickedSquare);
            }
        }

        private void ExecuteUciMoveOnBoard(string uciMove)
        {
            if (string.IsNullOrWhiteSpace(uciMove) || uciMove.Length < 4)
            {
                return;
            }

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

        private void DrawHintOnBoard(string from, string to)
        {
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
        }
    }
}
