using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using chess.Core;
using ChessDotNet;

namespace chess.UI.Controls
{
    public class BoardUI
    {
        public event Action<bool> MoveResult;
        public event Action<string> IsEatMove;
        private Canvas ChessCanvas;
        private const int TileSize = 60;
        private Rectangle[,] tiles;
        private TextBlock[,] pieces;
        private string selectedSquare = null;
        private ChessRules Rules;
        public Player currentPlayer;
        private int boardNumber;


        public BoardUI(Canvas canvas, ChessRules Rules, int boardNumber)
        {
            ChessCanvas = canvas;
            tiles = new Rectangle[8, 8];
            pieces = new TextBlock[8, 8];
            this.boardNumber = boardNumber;

            DrawBoard();
            DrawInitialPosition();

            this.Rules = Rules;
            currentPlayer = Player.White;
        }

        public string? GetKingSquare(Player player)
        {
            return BoardGeometry.GetKingSquare(player, pieces);
        }
        private Rectangle CreateTile(int row, int col, Brush color1, Brush color2)
        {
            return new Rectangle
            {
                Width = TileSize,
                Height = TileSize,
                Fill = (row + col) % 2 == 0 ? color1 : color2
            };
        }

        private void DrawBoard()
        {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    Rectangle tile;
                    if (boardNumber == 1)
                    {
                        var lightColor = (Brush)new BrushConverter().ConvertFromString("#FDF5E6");
                        var darkColor = (Brush)new BrushConverter().ConvertFromString("#8B4513");

                        tile = CreateTile(row, col, lightColor, darkColor);
                    }
                    else if (boardNumber == 2)
                    {
                        tile = CreateTile(row, col, Brushes.Ivory, Brushes.Firebrick);
                    }
                    else if (boardNumber == 3)
                    {

                        tile = CreateTile(row, col, Brushes.Bisque, Brushes.ForestGreen);
                    }
                    else
                    {
                        tile = CreateTile(row, col, Brushes.LightBlue, Brushes.SteelBlue);
                    }
                    Canvas.SetLeft(tile, col * TileSize);
                    Canvas.SetTop(tile, row * TileSize);
                    ChessCanvas.Children.Add(tile);
                    tiles[row, col] = tile;

                    TextBlock piece = new TextBlock
                    {
                        Width = TileSize,
                        Height = TileSize,
                        FontSize = TileSize * 0.7,
                        FontWeight = FontWeights.Bold,
                        TextAlignment = TextAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };


                    Canvas.SetLeft(piece, col * TileSize);
                    Canvas.SetTop(piece, row * TileSize);

                    ChessCanvas.Children.Add(piece);
                    pieces[row, col] = piece;


                    tile.MouseLeftButtonUp += Tile_Click;
                    piece.MouseLeftButtonUp += Tile_Click;
                }
            }
        }

        private void DrawInitialPosition()
        {
            string[] whiteBack = { "♖", "♘", "♗", "♕", "♔", "♗", "♘", "♖" };
            string[] blackBack = { "♜", "♞", "♝", "♛", "♚", "♝", "♞", "♜" };

            for (int i = 0; i < 8; i++)
            {
                pieces[7, i].Text = whiteBack[i];
                pieces[6, i].Text = "♙";

                pieces[1, i].Text = "♟";
                pieces[0, i].Text = blackBack[i];
            }
        }

        public void Tile_Click(object sender, MouseButtonEventArgs e)
        {
            Point pos = e.GetPosition(ChessCanvas);
            int col = (int)(pos.X / TileSize);
            int row = (int)(pos.Y / TileSize);

            string square = $"{(char)('a' + col)}{8 - row}";

            if (selectedSquare == null)
            {
                selectedSquare = square;
                Highlight(row, col, true);
            }
            else
            {
                bool move =TryMove(selectedSquare, square);
                if (move)
                {
                    MoveResult?.Invoke(true);
                }
                ClearHighlights();
                selectedSquare = null;

            }
        }

        public void MovePieceUI(string from, string to)
        {

            ChessCanvas.Dispatcher.Invoke(() =>
            {
                int fromCol = from[0] - 'a';
                int fromRow = 8 - (from[1] - '0');
                int toCol = to[0] - 'a';
                int toRow = 8 - (to[1] - '0');

                string piece = pieces[fromRow, fromCol].Text;


                if (piece == "♔" && from == "e1" && to == "g1")
                {
                    pieces[7, 5].Text = pieces[7, 7].Text;
                    pieces[7, 7].Text = "";
                }
                else if (piece == "♔" && from == "e1" && to == "c1")
                {
                    pieces[7, 3].Text = pieces[7, 0].Text;
                    pieces[7, 0].Text = "";
                }
                else if (piece == "♚" && from == "e8" && to == "g8")
                {
                    pieces[0, 5].Text = pieces[0, 7].Text;
                    pieces[0, 7].Text = "";
                }
                else if (piece == "♚" && from == "e8" && to == "c8")
                {
                    pieces[0, 3].Text = pieces[0, 0].Text;
                    pieces[0, 0].Text = "";
                }


                pieces[toRow, toCol].Text = piece;
                pieces[fromRow, fromCol].Text = "";
            });
        }

        private void Highlight(int row, int col, bool on)
        {
            if (on)
            {
                tiles[row, col].Stroke = Brushes.Red;
                tiles[row, col].StrokeThickness = 3;
            }
            else
            {
                tiles[row, col].Stroke = null;
                tiles[row, col].StrokeThickness = 0;
            }
        }

        public bool TryMove(string from, string to)
        {
            if (!Rules.IsMoveValid(from, to, currentPlayer))
            {

                return false;
            }
            int fromCol = from[0] - 'a';
            int fromRow = 8 - (from[1] - '0');
            int toCol = to[0] - 'a';
            int toRow = 8 - (to[1] - '0');

            // القطعة اللي بتتحرك
            string movingPiece = pieces[fromRow, fromCol].Text;

            // القطعة اللي في الهدف (لو فيه)
            string targetPiece = pieces[toRow, toCol].Text;

            // لو فيه قطعة في المكان الهدف → يبقى capture
            if (!string.IsNullOrEmpty(targetPiece))
            {
                IsEatMove?.Invoke(targetPiece); // نبعت القطعة اللي اتاكلت
            }
            Rules.MakeMove(from, to, currentPlayer);
            MovePieceUI(from, to);

            if (currentPlayer == Player.White)
            {
                currentPlayer = Player.Black;
            }
            else
            {
                currentPlayer = Player.White;
            }
            return true;

        }


        public string BoardToFEN()
        {
            string fen = "";
            for (int row = 0; row < 8; row++)
            {
                int emptyCount = 0;
                for (int col = 0; col < 8; col++)
                {
                    string piece = pieces[row, col].Text;
                    if (string.IsNullOrEmpty(piece))
                    {
                        emptyCount++;
                    }
                    else
                    {
                        if (emptyCount > 0)
                        {
                            fen += emptyCount.ToString();
                            emptyCount = 0;
                        }
                        fen += GetFenChar(piece);
                    }
                }
                if (emptyCount > 0)
                {
                    fen += emptyCount.ToString();
                }

                if (row != 7)
                {
                    fen += "/";
                }
            }

            if (currentPlayer == Player.White)
            {
                fen += " w";
            }
            else
            {
                fen += " b";
            }
            fen += " KQkq - 0 1";
            return fen;
        }


        private char GetFenChar(string piece)
        {
            return piece switch
            {
                "♙" => 'P',
                "♖" => 'R',
                "♘" => 'N',
                "♗" => 'B',
                "♕" => 'Q',
                "♔" => 'K',
                "♟" => 'p',
                "♜" => 'r',
                "♞" => 'n',
                "♝" => 'b',
                "♛" => 'q',
                "♚" => 'k',
                _ => ' '
            };
        }
        //public string BoardToFEN()
        //{
        //    string fen = "";
        //    for (int row = 0; row < 8; row++)
        //    {
        //        int emptyCount = 0;
        //        int rowCellCount = 0; // عداد للتأكد إن كل صف 8 مربعات بس

        //        for (int col = 0; col < 8; col++)
        //        {
        //            string piece = pieces[row, col].Text?.Trim(); // التنظيف مهم جداً

        //            if (string.IsNullOrEmpty(piece))
        //            {
        //                emptyCount++;
        //            }
        //            else
        //            {
        //                char c = GetFenChar(piece);
        //                if (c == ' ') // لو النص مش رمز شطرنج حقيقي
        //                {
        //                    emptyCount++;
        //                }
        //                else
        //                {
        //                    if (emptyCount > 0)
        //                    {
        //                        fen += emptyCount.ToString();
        //                        rowCellCount += emptyCount;
        //                        emptyCount = 0;
        //                    }
        //                    fen += c;
        //                    rowCellCount++;
        //                }
        //            }
        //        }

        //        if (emptyCount > 0)
        //        {
        //            fen += emptyCount.ToString();
        //            rowCellCount += emptyCount;
        //        }

        //        // سطر للتأكد (ممكن تمسحه بعد ما تحل المشكلة)
        //        if (rowCellCount != 8)
        //            System.Diagnostics.Debug.WriteLine($"Error: Row {row} has {rowCellCount} cells!");

        //        if (row != 7) fen += "/";
        //    }

        //    fen += (currentPlayer == Player.White) ? " w" : " b";
        //    fen += " KQkq - 0 1";
        //    return fen;
        //}

        //private char GetFenChar(string piece)
        //{
        //    // عملنا Trim عشان لو فيه أي مسافة مختفية حول الرمز
        //    return piece.Trim() switch
        //    {
        //        "♙" => 'P',
        //        "♖" => 'R',
        //        "♘" => 'N',
        //        "♗" => 'B',
        //        "♕" => 'Q',
        //        "♔" => 'K',
        //        "♟" => 'p',
        //        "♜" => 'r',
        //        "♞" => 'n',
        //        "♝" => 'b',
        //        "♛" => 'q',
        //        "♚" => 'k',
        //        _ => ' '
        //    };
        //}

        private void ClearHighlights()
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Highlight(r, c, false);
                }
            }
        }

        public string GetPieceAt(int row, int col)
        {
            if (row < 0 || row >= 8 || col < 0 || col >= 8)
                return "";

            if (pieces[row, col] == null)
                return "";

            string text = "";
            // Use Dispatcher to safely access UI elements
            ChessCanvas.Dispatcher.Invoke(() =>
            {
                text = pieces[row, col].Text;
            });

            return text;
        }

        public void SetPieceAt(int row, int col, string text)
        {
            if (row < 0 || row >= 8 || col < 0 || col >= 8)
                return;

            if (pieces[row, col] == null)
                return;

            ChessCanvas.Dispatcher.Invoke(() =>
            {
                pieces[row, col].Text = text;
            });
        }

        public ChessRules GetGame()
        {
            return Rules;
        }

        public bool IsMoveValid(string from, string to, Player player)
        {
            return Rules.IsMoveValid(from, to, player);
        }

        public void MakeMoveForAI(string from, string to)
        {
            int fromCol = from[0] - 'a';
            int fromRow = 8 - (from[1] - '0');

            int toCol = to[0] - 'a';
            int toRow = 8 - (to[1] - '0');

            string piece = GetPieceAt(fromRow, fromCol);

            SetPieceAt(toRow, toCol, piece);
            SetPieceAt(fromRow, fromCol, "");
        }

    }
}