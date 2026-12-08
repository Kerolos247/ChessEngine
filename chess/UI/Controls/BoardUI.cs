using chess.Core;
using chess.Models;
using chess.Services;
using chess.UI.Helpers;
using ChessDotNet;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using Point = System.Windows.Point;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace chess.UI.Controls
{
    public class BoardUI
    {
        public event Action<bool> MoveResult;
        public event Action<string, string, string> Calculate;
        public event Action<string> IsEatMove;
        public event Action<bool> MoveAi;

        public string currentPlayerOnline = "";
        private readonly Canvas _chessCanvas;
        private const int TileSize = 60;
        private readonly Rectangle[,] _tiles;
        private readonly TextBlock[,] _pieces;

        public string LastMoveFrom { get; set; }
        public string LastMoveTo { get; set; }

        private readonly BoardThemeRenderer _themeRenderer;
        private readonly PieceDisplayManager _pieceManager;
        private readonly BoardSelectionVisualizer _selectionVisualizer;
        private ChessRules _rules;

        public Player currentPlayer { get; set; }

        private bool IsComputer;
        private bool Isfreind;

        private ChessHistoryManager _historyManager;

        public BoardUI(Canvas canvas, int boardNumber, string currentPlayerOnline2, bool isComputer, ChessHistoryManager historyManager,
            bool isfreind)
        {
            _chessCanvas = canvas;
            _tiles = new Rectangle[8, 8];
            _pieces = new TextBlock[8, 8];
            IsComputer = isComputer;
            Isfreind = isfreind;
            _historyManager = historyManager;
            currentPlayer = Player.White;
            this.currentPlayerOnline = currentPlayerOnline2;

            _themeRenderer = new BoardThemeRenderer(_chessCanvas);
            _pieceManager = new PieceDisplayManager(_pieces, _chessCanvas);
            _selectionVisualizer = new BoardSelectionVisualizer(_tiles);

            _themeRenderer.Render(boardNumber, _tiles, _pieces, Tile_Click);
            _pieceManager.DrawInitialPosition();
        }

        public void SetGame(ChessRules game)
        {
            this._rules = game;
        }

        public string? GetKingSquare(Player player)
        {
            return BoardGeometry.GetKingSquare(player, _pieces);
        }

        public async void Tile_Click(object sender, MouseButtonEventArgs e)
        {
            Point pos = e.GetPosition(_chessCanvas);
            int col = (int)(pos.X / TileSize);
            int row = (int)(pos.Y / TileSize);

            string square = ChessCoordinates.ToSquare(row, col);

            if (_selectionVisualizer.SelectedSquare == null)
            {
                _selectionVisualizer.SelectedSquare = square;
                _selectionVisualizer.Highlight(row, col, true);
            }
            else
            {
                string BeforFen = BoardToFEN();
                string fromSquare = _selectionVisualizer.SelectedSquare;
                string fullMove = fromSquare + square;

                if (!_historyManager.CanRedo)
                {
                    char? promotionPiece = null;

                    if (IsPromotionMove(fromSquare, square))
                    {

                        promotionPiece = await GetUserPromotionChoiceAsync();

                        if (!promotionPiece.HasValue)
                        {
                            _selectionVisualizer.ClearHighlights();
                            _selectionVisualizer.SelectedSquare = null;
                            return;
                        }
                    }

                    bool move = TryMove(fromSquare, square, currentPlayerOnline, IsComputer, promotionPiece);
                    string AfterFen = BoardToFEN();

                    if (move)
                    {
                        MoveResult?.Invoke(true);
                        Calculate?.Invoke(BeforFen, AfterFen, fullMove);
                    }
                }

                _selectionVisualizer.ClearHighlights();
                _selectionVisualizer.SelectedSquare = null;
            }
        }

        private Task<char?> GetUserPromotionChoiceAsync()
        {
            var tcs = new TaskCompletionSource<char?>();

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var win = new PromotionWindow
                {
                    Owner = System.Windows.Application.Current.MainWindow
                };

                bool? result = win.ShowDialog();

                if (result == true)
                {
                    tcs.SetResult(win.SelectedPiece);
                }
                else
                {
                    tcs.SetResult(null);
                }
            });

            return tcs.Task;
        }

        private bool IsPromotionMove(string fromSquare, string toSquare)
        {
            var (fromRow, fromCol) = ChessCoordinates.FromSquare(fromSquare);
            string piece = GetPieceAt(fromRow, fromCol);

            if (string.IsNullOrEmpty(piece)) return false;

            bool isPawn = piece.Equals("P", StringComparison.OrdinalIgnoreCase) ||
                          piece.Equals("♙") || piece.Equals("♟") ||
                          piece.ToLower().Contains("pawn");

            if (!isPawn) return false;

            char lastChar = toSquare[toSquare.Length - 1];
            return lastChar == '8' || lastChar == '1';
        }

        private string GetPromotionSymbol(char promotionChar, Player player)
        {
            bool isWhite = (player == Player.White);

            return char.ToUpper(promotionChar) switch
            {
                'Q' => isWhite ? "♕" : "♛",
                'R' => isWhite ? "♖" : "♜",
                'B' => isWhite ? "♗" : "♝",
                'N' => isWhite ? "♘" : "♞",
                _ => isWhite ? "♕" : "♛"
            };
        }

        public bool TryMove(string from, string to, string currentPlayerOnline, bool isComputer, char? promotion = null)
        {
            move move = new move { From = from, To = to };

            string pieceSymbolFrom = GetPieceAt(ChessCoordinates.FromSquare(from).row, ChessCoordinates.FromSquare(from).col);
            move.Piece = pieceSymbolFrom;

            if (isComputer)
            {
                var (row, col) = ChessCoordinates.FromSquare(from);
                string pieceToMove = GetPieceAt(row, col);

                if (string.IsNullOrEmpty(pieceToMove))
                {
                    return false;
                }

                bool isPieceWhite = ChessUtils.IsWhitePiece(pieceToMove);
                if (!isPieceWhite)
                {
                    return false;
                }
            }

            if (currentPlayerOnline != "")
            {
                var (row, col) = ChessCoordinates.FromSquare(from);
                string pieceToMove = GetPieceAt(row, col);

                if (string.IsNullOrEmpty(pieceToMove))
                {
                    return false;
                }

                bool isPieceWhite = ChessUtils.IsWhitePiece(pieceToMove);
                bool isPlayerWhite = currentPlayerOnline.Equals("white", StringComparison.OrdinalIgnoreCase);

                if (isPieceWhite != isPlayerWhite)
                {
                    return false;
                }
            }

            if (!_rules.IsMoveValid(from, to, currentPlayer, promotion))
            {
                return false;
            }

            var (toRow, toCol) = ChessCoordinates.FromSquare(to);
            string targetPiece = GetPieceAt(toRow, toCol);

            if (!string.IsNullOrEmpty(targetPiece))
            {
                move.IsCapture = true;
                move.CapturedPiece = targetPiece;
                move.PlacePiece = to;

                IsEatMove?.Invoke(targetPiece);
            }

            Result? status = _rules.MakeMove(from, to, currentPlayer, promotion);

            if(status?.Status == GameStatus.Checkmate)
            {
               move.IsCheckmate = true;
               move.King = status.King;
            }
            else if (status?.Status == GameStatus.Check)
            {
                move.IsCheck = true;
                move.King = status.King;

            }

            MovePieceUI(from, to);

            if (promotion != null)
            {
                string newSymbol = GetPromotionSymbol(promotion.Value, currentPlayer);
                SetPieceAt(toRow, toCol, newSymbol);
            }

            LastMoveFrom = from;
            LastMoveTo = to;

            currentPlayer = (currentPlayer == Player.White) ? Player.Black : Player.White;

            if (currentPlayer == Player.White && !isComputer && !Isfreind)
            {
                MoveAi?.Invoke(true);
            }

            _historyManager.RegisterMove(move);
            return true;
        }

        public void MovePieceUI(string from, string to)
        {
            _pieceManager.MovePieceUI(from, to);
        }

        public void MovePieceUI2(string from, string NamePiece)
        {
            _pieceManager.MovePieceUI2(from, NamePiece);
        }

        public string BoardToFEN()
        {
            return _rules.GetCurrentFen();
        }

        public string GetPieceAt(int row, int col)
        {

            return _pieceManager.GetPieceAt(row, col)?.Symbol ?? "";
        }

        public void SetPieceAt(int row, int col, string text)
        {
            _pieceManager.SetPieceAt(row, col, text);
        }

    }
}
