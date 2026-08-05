using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using chess.Core;
using chess.UI.Helpers;
using ChessDotNet;
using Point = System.Windows.Point;
using Rectangle = System.Windows.Shapes.Rectangle;


namespace chess.UI.Controls
{
    public class BoardUI
    {
        public event Action<bool> MoveResult;
        public event Action<string,string,string> Calculate;
        public event Action<string> IsEatMove;
       

        public string currentPlayerOnline="";
        private readonly Canvas _chessCanvas;
        private const int TileSize = 60;
        private readonly Rectangle[,] _tiles; 
        private readonly TextBlock[,] _pieces;


        //var lastFrom = boardUI.LastMoveFrom; // إذا كان متوفر بـ BoardUI
        //var lastTo = boardUI.LastMoveTo;


        public  string LastMoveFrom { get; set; }
        public  string LastMoveTo { get; set; }

        private readonly BoardThemeRenderer _themeRenderer;
        private readonly PieceDisplayManager _pieceManager;
        private readonly BoardSelectionVisualizer _selectionVisualizer;
        private ChessRules _rules;

        public Player currentPlayer { get; set; }

        public BoardUI(Canvas canvas,int boardNumber, string currentPlayerOnline2)
        {
            _chessCanvas = canvas;
            _tiles = new Rectangle[8, 8];
            _pieces = new TextBlock[8, 8];
           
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

        public void Tile_Click(object sender, MouseButtonEventArgs e)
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

                string fullMove = _selectionVisualizer.SelectedSquare + square;

                bool move = TryMove(_selectionVisualizer.SelectedSquare, square,currentPlayerOnline);
                string AfterFen = BoardToFEN();

                if (move)
                {
                    MoveResult?.Invoke(true);
                    Calculate?.Invoke(BeforFen, AfterFen, fullMove);
                }
                _selectionVisualizer.ClearHighlights();
                _selectionVisualizer.SelectedSquare = null;
            }
        }

        public bool TryMove(string from, string to,string currentPlayerOnline)
        {

            if (currentPlayerOnline != "")
            {

              
                var (row, col) = ChessCoordinates.FromSquare(from);
                string pieceToMove = _pieceManager.GetPieceAt(row, col);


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


            if (!_rules.IsMoveValid(from, to, currentPlayer))
            {
                return false;
            }

            
            var (toRow, toCol) = ChessCoordinates.FromSquare(to);
            string targetPiece = _pieceManager.GetPieceAt(toRow, toCol);

            if (!string.IsNullOrEmpty(targetPiece))
            {
                IsEatMove?.Invoke(targetPiece);
            }

           
            _rules.MakeMove(from, to, currentPlayer);
            MovePieceUI(from, to);

            LastMoveFrom = from;
            LastMoveTo = to;

            
            currentPlayer = (currentPlayer == Player.White) ? Player.Black : Player.White;

            return true;
        }

        public void MovePieceUI(string from, string to)
        {
            _pieceManager.MovePieceUI(from, to);
        }

        public string BoardToFEN()
        {
            return _pieceManager.BoardToFEN(currentPlayer);
        }

        public string GetPieceAt(int row, int col)
        {
            return _pieceManager.GetPieceAt(row, col);
        }

        public void SetPieceAt(int row, int col, string text)
        {
            _pieceManager.SetPieceAt(row, col, text);
        }

        public ChessRules GetGame()
        {
            return _rules;
        }

        public bool IsMoveValid(string from, string to, Player player)
        {
            return _rules.IsMoveValid(from, to, player);
        }

        public void MakeMoveForAI(string from, string to)
        {
            var (fromRow, fromCol) = ChessCoordinates.FromSquare(from);
            var (toRow, toCol) = ChessCoordinates.FromSquare(to);

            string piece = GetPieceAt(fromRow, fromCol);

            SetPieceAt(toRow, toCol, piece);
            SetPieceAt(fromRow, fromCol, "");
        }
    }
}