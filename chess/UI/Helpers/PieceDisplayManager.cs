using System.Windows.Controls;
using chess.Core;
using Piece = chess.Models.Piece;
namespace chess.UI.Helpers
{
    public class PieceDisplayManager
    {
        private readonly TextBlock[,] _piecesUI;
        private readonly Piece[,] _board;      
        private readonly Canvas _canvas;

        private static readonly char[] Columns = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h' };

        public PieceDisplayManager(TextBlock[,] pieces, Canvas canvas)
        {
            _piecesUI = pieces;
            _board = new Piece[8, 8];
            _canvas = canvas;
        }

        /// <summary>
        /// رسم وتجهيز الوضع الابتدائي للرقعة وإنشاء كائنات Piece
        /// </summary>
        public void DrawInitialPosition()
        {
            string[] whiteBack = { "♖", "♘", "♗", "♕", "♔", "♗", "♘", "♖" };
            string[] blackBack = { "♜", "♞", "♝", "♛", "♚", "♝", "♞", "♜" };

            _canvas.Dispatcher.Invoke(() =>
            {
                for (int col = 0; col < 8; col++)
                {
                    string colLetter = Columns[col].ToString();

                    // 1. القطع الرئيسية للأسود (الصف 8 -> Index 0)
                    SetupPiece(0, col, blackBack[col], $"{colLetter}8");

                    // 2. بيادق الأسود (الصف 7 -> Index 1)
                    SetupPiece(1, col, "♟", $"{colLetter}7");

                    // 3. تفريغ الخانات الفاضية في المنتصف (الصفوف من 2 لـ 5)
                    for (int row = 2; row <= 5; row++)
                    {
                        _board[row, col] = null;
                        _piecesUI[row, col].Text = "";
                    }

                    // 4. بيادق الأبيض (الصف 2 -> Index 6)
                    SetupPiece(6, col, "♙", $"{colLetter}2");

                    // 5. القطع الرئيسية للأبيض (الصف 1 -> Index 7)
                    SetupPiece(7, col, whiteBack[col], $"{colLetter}1");
                }
            });
        }

        /// <summary>
        /// الحصول على أوبجكت القطعة في مربع معين
        /// </summary>
        public Piece GetPieceAt(int row, int col)
        {
            if (IsOutOfBounds(row, col)) return null;
            return _board[row, col];
        }

        /// <summary>
        /// الحصول على رمز القطعة في مربع معين (عن طريق إحداثيات الشطرنج مثل "e4")
        /// </summary>
        public string GetPieceSymbolAt(string square)
        {
            var (row, col) = ChessCoordinates.FromSquare(square);
            return GetPieceAt(row, col)?.Symbol ?? "";
        }

        /// <summary>
        /// تحريك قطعة من مربع إلى آخر وتحديث سجل الحركات والواجهة
        /// </summary>
        public void MovePieceUI(string from, string to)
        {
            _canvas.Dispatcher.Invoke(() =>
            {
                var (fromRow, fromCol) = ChessCoordinates.FromSquare(from);
                var (toRow, toCol) = ChessCoordinates.FromSquare(to);

                Piece movingPiece = _board[fromRow, fromCol];
                if (movingPiece == null) return;

                // التعامل مع التبييت (Castling) قبل نقل الملك
                HandleCastlingUI(movingPiece.Symbol, from, to);

                // تسطيل الحركة للقطعة
                movingPiece.AddMove(to);

                // نقل القطعة في الـ Board
                _board[toRow, toCol] = movingPiece;
                _board[fromRow, fromCol] = null;

                // تحديث الشاشة
                _piecesUI[toRow, toCol].Text = movingPiece.Symbol;
                _piecesUI[fromRow, fromCol].Text = "";
            });
        }
        /// <summary>
        /// تعيين اسم أو رمز القطعة في مربع محدد مباشرة
        /// </summary>
        public void MovePieceUI2(string from, string namePiece)
        {
            _canvas.Dispatcher.Invoke(() =>
            {
                var (fromRow, fromCol) = ChessCoordinates.FromSquare(from);

                // لو القطعة موجودة بنحدث رمزها، لو مش موجودة بننشئ قطعة جديدة
                if (_board[fromRow, fromCol] != null)
                {
                    _board[fromRow, fromCol].Symbol = namePiece;
                }
                else
                {
                    _board[fromRow, fromCol] = new Piece(namePiece, from);
                }

                _piecesUI[fromRow, fromCol].Text = namePiece;
            });
        }

        /// <summary>
        /// التراجع عن حركة لقطعة معينة في مربع معين (Undo)
        /// </summary>
        public bool UndoMove(string currentSquare)
        {
            var (row, col) = ChessCoordinates.FromSquare(currentSquare);
            Piece piece = _board[row, col];

            if (piece != null && piece.CanUndo())
            {
                string previousPosition = piece.Moves[piece.CurrentMoveIndex - 1];
                piece.Undo();

                var (prevRow, prevCol) = ChessCoordinates.FromSquare(previousPosition);

                // نقل القطعة للمكان القديم
                _board[prevRow, prevCol] = piece;
                _board[row, col] = null;

                _canvas.Dispatcher.Invoke(() =>
                {
                    _piecesUI[prevRow, prevCol].Text = piece.Symbol;
                    _piecesUI[row, col].Text = "";
                });

                return true;
            }
            return false;
        }

        /// <summary>
        /// إرجاع حركة تم التراجع عنها (Redo)
        /// </summary>
        public bool RedoMove(string currentSquare)
        {
            var (row, col) = ChessCoordinates.FromSquare(currentSquare);
            Piece piece = _board[row, col];

            if (piece != null && piece.CanRedo())
            {
                piece.Redo();
                string nextPosition = piece.CurrentPosition;
                var (nextRow, nextCol) = ChessCoordinates.FromSquare(nextPosition);

                // نقل القطعة للمكان الجديد
                _board[nextRow, nextCol] = piece;
                _board[row, col] = null;

                _canvas.Dispatcher.Invoke(() =>
                {
                    _piecesUI[nextRow, nextCol].Text = piece.Symbol;
                    _piecesUI[row, col].Text = "";
                });

                return true;
            }
            return false;
        }

        /// <summary>
        /// تعيين قطعة يدوياً في مربع محدد
        /// </summary>
        public void SetPieceAt(int row, int col, string symbol)
        {
            if (IsOutOfBounds(row, col)) return;

            string square = ChessCoordinates.ToSquare(row, col);

            _canvas.Dispatcher.Invoke(() =>
            {
                if (string.IsNullOrEmpty(symbol))
                {
                    _board[row, col] = null;
                    _piecesUI[row, col].Text = "";
                }
                else
                {
                    _board[row, col] = new Piece(symbol, square);
                    _piecesUI[row, col].Text = symbol;
                }
            });
        }

        #region Helper Methods

        private void SetupPiece(int row, int col, string symbol, string initialPosition)
        {
            _board[row, col] = new Piece(symbol, initialPosition);
            _piecesUI[row, col].Text = symbol;
        }

        private void HandleCastlingUI(string pieceSymbol, string from, string to)
        {
            // التبييت للأبيض
            if (pieceSymbol == "♔" && from == "e1" && to == "g1") MoveRookForCastling(7, 7, 7, 5, "f1");
            else if (pieceSymbol == "♔" && from == "e1" && to == "c1") MoveRookForCastling(7, 0, 7, 3, "d1");

            // التبييت للأسود
            else if (pieceSymbol == "♚" && from == "e8" && to == "g8") MoveRookForCastling(0, 7, 0, 5, "f8");
            else if (pieceSymbol == "♚" && from == "e8" && to == "c8") MoveRookForCastling(0, 0, 0, 3, "d8");
        }

        private void MoveRookForCastling(int rookFromRow, int rookFromCol, int rookToRow, int rookToCol, string newSquare)
        {
            Piece rook = _board[rookFromRow, rookFromCol];
            if (rook != null)
            {
                rook.AddMove(newSquare);
                _board[rookToRow, rookToCol] = rook;
                _board[rookFromRow, rookFromCol] = null;

                _piecesUI[rookToRow, rookToCol].Text = rook.Symbol;
                _piecesUI[rookFromRow, rookFromCol].Text = "";
            }
        }

        private bool IsOutOfBounds(int row, int col) => row < 0 || row >= 8 || col < 0 || col >= 8;

        #endregion
    }
}