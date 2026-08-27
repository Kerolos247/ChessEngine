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

                    // التحقق من الترقية تمرير مربع البداية والنهاية
                    if (IsPromotionMove(fromSquare, square))
                    {
                        // انتظار اختيار اللاعب تفاعلياً من الـ Dialog
                        promotionPiece = await GetUserPromotionChoiceAsync();

                        // لو اللاعب ألغى الاختيار أو ما اختارش قطعة
                        if (!promotionPiece.HasValue)
                        {
                            _selectionVisualizer.ClearHighlights();
                            _selectionVisualizer.SelectedSquare = null;
                            return;
                        }
                    }

                    // تنفيذ الحركة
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

            // التشغيل على الـ UI Thread مع تحديد النوع بوضوح لعدم التعارض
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
                    tcs.SetResult(null); // إلغاء الاختيار
                }
            });

            return tcs.Task;
        }

        private bool IsPromotionMove(string fromSquare, string toSquare)
        {
            var (fromRow, fromCol) = ChessCoordinates.FromSquare(fromSquare);
            string piece = GetPieceAt(fromRow, fromCol);

            if (string.IsNullOrEmpty(piece)) return false;

            // التأكد أن القطعة هي بيدق
            bool isPawn = piece.Equals("P", StringComparison.OrdinalIgnoreCase) ||
                          piece.Equals("♙") || piece.Equals("♟") ||
                          piece.ToLower().Contains("pawn");

            if (!isPawn) return false;

            // المربع المستهدف يجب أن يكون في الصف الأخير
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

            // جلب رمز القطعة كنص للتحقق منها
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

            _rules.MakeMove(from, to, currentPlayer, promotion);

            // تحريك القطعة في الواجهة
            MovePieceUI(from, to);

            // تحديث شكل القطعة المترقية في الواجهة بعد الحركة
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
            // ترجع الـ Symbol الخاص بالقطعة كنص ليتوافق مع باقي الفحوصات والـ ChessUtils
            return _pieceManager.GetPieceAt(row, col)?.Symbol ?? "";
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

        public bool UndoMoveUI(string currentSquare)
        {
            return _pieceManager.UndoMove(currentSquare);
        }

        public bool RedoMoveUI(string currentSquare)
        {
            return _pieceManager.RedoMove(currentSquare);
        }
    }
}
//using System;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Input;
//using System.Windows.Shapes;
//using chess.Core;
//using chess.UI.Helpers;
//using ChessDotNet;
//using Point = System.Windows.Point;
//using Rectangle = System.Windows.Shapes.Rectangle;
//using chess.Services;
//using chess.Models;

//namespace chess.UI.Controls
//{
//    public class BoardUI
//    {
//        public event Action<bool> MoveResult;
//        public event Action<string, string, string> Calculate;
//        public event Action<string> IsEatMove;
//        public event Action<bool> MoveAi;

//        public string currentPlayerOnline = "";
//        private readonly Canvas _chessCanvas;
//        private const int TileSize = 60;
//        private readonly Rectangle[,] _tiles;
//        private readonly TextBlock[,] _pieces;

//        public string LastMoveFrom { get; set; }
//        public string LastMoveTo { get; set; }

//        private readonly BoardThemeRenderer _themeRenderer;
//        private readonly PieceDisplayManager _pieceManager;
//        private readonly BoardSelectionVisualizer _selectionVisualizer;
//        private ChessRules _rules;

//        public Player currentPlayer { get; set; }

//        private bool IsComputer;
//        private bool Isfreind;

//        private ChessHistoryManager _historyManager;

//        public BoardUI(Canvas canvas, int boardNumber, string currentPlayerOnline2, bool isComputer, ChessHistoryManager historyManager,
//            bool isfreind)
//        {
//            _chessCanvas = canvas;
//            _tiles = new Rectangle[8, 8];
//            _pieces = new TextBlock[8, 8];
//            IsComputer = isComputer;
//            Isfreind = isfreind;
//            _historyManager = historyManager;
//            currentPlayer = Player.White;
//            this.currentPlayerOnline = currentPlayerOnline2;

//            _themeRenderer = new BoardThemeRenderer(_chessCanvas);
//            _pieceManager = new PieceDisplayManager(_pieces, _chessCanvas);
//            _selectionVisualizer = new BoardSelectionVisualizer(_tiles);

//            _themeRenderer.Render(boardNumber, _tiles, _pieces, Tile_Click);
//            _pieceManager.DrawInitialPosition();
//        }

//        public void SetGame(ChessRules game)
//        {
//            this._rules = game;
//        }

//        public string? GetKingSquare(Player player)
//        {
//            return BoardGeometry.GetKingSquare(player, _pieces);
//        }

//        public void Tile_Click(object sender, MouseButtonEventArgs e)
//        {
//            Point pos = e.GetPosition(_chessCanvas);
//            int col = (int)(pos.X / TileSize);
//            int row = (int)(pos.Y / TileSize);

//            string square = ChessCoordinates.ToSquare(row, col);

//            if (_selectionVisualizer.SelectedSquare == null)
//            {
//                _selectionVisualizer.SelectedSquare = square;
//                _selectionVisualizer.Highlight(row, col, true);
//            }
//            else
//            {
//                string BeforFen = BoardToFEN();

//                string fullMove = _selectionVisualizer.SelectedSquare + square;

//                if (!_historyManager.CanRedo)
//                {
//                    // تنفيذ النقلة
//                    bool move = TryMove(_selectionVisualizer.SelectedSquare, square, currentPlayerOnline, IsComputer);
//                    string AfterFen = BoardToFEN();

//                    if (move)
//                    {
//                        MoveResult?.Invoke(true);
//                        Calculate?.Invoke(BeforFen, AfterFen, fullMove);
//                    }
//                }

//                _selectionVisualizer.ClearHighlights();
//                _selectionVisualizer.SelectedSquare = null;
//            }
//        }

//        /// <summary>
//        /// فحص ما إذا كانت النقلة الحالية عبارة عن ترقية بيدق
//        /// </summary>
//        public bool IsPromotionMove(string from, string to, Player player)
//        {
//            var (fromRow, fromCol) = ChessCoordinates.FromSquare(from);
//            string piece = GetPieceAt(fromRow, fromCol);

//            // التحقق من أن القطعة التي تتحرك هي عسكري/بيدق (رمز P أو p)
//            if (piece.Equals("P", StringComparison.OrdinalIgnoreCase))
//            {
//                // إذا كان الأبيض وصل للصف الثامن (Row 8) أو الأسود وصل للصف الأول (Row 1)
//                if ((player == Player.White && to.EndsWith("8")) ||
//                    (player == Player.Black && to.EndsWith("1")))
//                {
//                    return true;
//                }
//            }
//            return false;
//        }

//        /// <summary>
//        /// نافذة بسيطة لاختيار القطعة المترقى إليها (يمكنك استبدالها بـ Custom Dialog أرق)
//        /// </summary>
//        private char ShowPromotionDialog()
//        {
//            // كمثال سريع: Queen كافتراضي
//            // يمكنك فتح Window مخصصة فيها صور (Queen, Rook, Bishop, Knight) وتُرجع الحرف المختار
//            return 'Q';
//        }

//        public bool TryMove(string from, string to, string currentPlayerOnline, bool isComputer, char? promotionChoice = null)
//        {
//            move move = new move { From = from, To = to };

//            // جلب رمز القطعة كنص للتحقق منها
//            string pieceSymbolFrom = GetPieceAt(ChessCoordinates.FromSquare(from).row, ChessCoordinates.FromSquare(from).col);
//            move.Piece = pieceSymbolFrom;

//            if (isComputer)
//            {
//                var (row, col) = ChessCoordinates.FromSquare(from);
//                string pieceToMove = GetPieceAt(row, col);

//                if (string.IsNullOrEmpty(pieceToMove))
//                {
//                    return false;
//                }

//                bool isPieceWhite = ChessUtils.IsWhitePiece(pieceToMove);
//                if (!isPieceWhite)
//                {
//                    return false;
//                }
//            }

//            if (currentPlayerOnline != "")
//            {
//                var (row, col) = ChessCoordinates.FromSquare(from);
//                string pieceToMove = GetPieceAt(row, col);

//                if (string.IsNullOrEmpty(pieceToMove))
//                {
//                    return false;
//                }

//                bool isPieceWhite = ChessUtils.IsWhitePiece(pieceToMove);
//                bool isPlayerWhite = currentPlayerOnline.Equals("white", StringComparison.OrdinalIgnoreCase);

//                if (isPieceWhite != isPlayerWhite)
//                {
//                    return false;
//                }
//            }

//            // 1. التحقق من الترقية قبل التأكد من صحة النقلة
//            char? promotionPiece = promotionChoice;
//            if (IsPromotionMove(from, to, currentPlayer) && promotionPiece == null)
//            {
//                // إذا لم يتم تمرير قطعة ترقية (مثلاً في دور اللاعبش البشري)، نطلب منه الاختيار
//                promotionPiece = ShowPromotionDialog();
//            }

//            // 2. التحقق من صحة النقلة مع إرسال قطعة الترقية
//            if (!_rules.IsMoveValid(from, to, currentPlayer, promotionPiece))
//            {
//                return false;
//            }

//            var (toRow, toCol) = ChessCoordinates.FromSquare(to);
//            string targetPiece = GetPieceAt(toRow, toCol);

//            if (!string.IsNullOrEmpty(targetPiece))
//            {
//                move.IsCapture = true;
//                move.CapturedPiece = targetPiece;
//                move.PlacePiece = to;
//                IsEatMove?.Invoke(targetPiece);
//            }

//            // 3. تنفيذ النقلة في الـ Engine
//            _rules.MakeMove(from, to, currentPlayer, promotionPiece);

//            // 4. تحريك القطعة في الـ UI وتغيير شكلها لو حصلت ترقية
//            MovePieceUI(from, to);

//            if (promotionPiece.HasValue)
//            {
//                // تغيير رمز البيدق إلى القطعة الجديدة في مربع الوصول (مثلاً 'Q' أو 'q')
//                string newPieceSymbol = (currentPlayer == Player.White)
//                    ? promotionPiece.Value.ToString().ToUpper()
//                    : promotionPiece.Value.ToString().ToLower();

//                SetPieceAt(toRow, toCol, newPieceSymbol);
//            }

//            LastMoveFrom = from;
//            LastMoveTo = to;

//            currentPlayer = (currentPlayer == Player.White) ? Player.Black : Player.White;

//            if (currentPlayer == Player.White && !isComputer && !Isfreind)
//            {
//                MoveAi?.Invoke(true);
//            }

//            _historyManager.RegisterMove(move);
//            return true;
//        }

//        public void MovePieceUI(string from, string to)
//        {
//            _pieceManager.MovePieceUI(from, to);
//        }

//        public void MovePieceUI2(string from, string NamePiece)
//        {
//            _pieceManager.MovePieceUI2(from, NamePiece);
//        }

//        public string BoardToFEN()
//        {
//            return _rules.GetCurrentFen();
//        }

//        public string GetPieceAt(int row, int col)
//        {
//            return _pieceManager.GetPieceAt(row, col)?.Symbol ?? "";
//        }

//        public void SetPieceAt(int row, int col, string text)
//        {
//            _pieceManager.SetPieceAt(row, col, text);
//        }

//        public ChessRules GetGame()
//        {
//            return _rules;
//        }

//        public bool IsMoveValid(string from, string to, Player player, char? promotion = null)
//        {
//            return _rules.IsMoveValid(from, to, player, promotion);
//        }

//        public void MakeMoveForAI(string from, string to)
//        {
//            var (fromRow, fromCol) = ChessCoordinates.FromSquare(from);
//            var (toRow, toCol) = ChessCoordinates.FromSquare(to);

//            string piece = GetPieceAt(fromRow, fromCol);

//            SetPieceAt(toRow, toCol, piece);
//            SetPieceAt(fromRow, fromCol, "");
//        }

//        public bool UndoMoveUI(string currentSquare)
//        {
//            return _pieceManager.UndoMove(currentSquare);
//        }

//        public bool RedoMoveUI(string currentSquare)
//        {
//            return _pieceManager.RedoMove(currentSquare);
//        }
//    }
//}