using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ChessDotNet;

namespace chess
{
    public class BoardUI
    {
        private Canvas ChessCanvas;
        private const int TileSize = 60;
        private Rectangle[,] tiles;
        private TextBlock[,] pieces;
        private string selectedSquare = null;
        private ChessRules game;
        private Player currentPlayer;


        public BoardUI(Canvas canvas, ChessRules game)
        {
            this.ChessCanvas = canvas;
            this.tiles = new Rectangle[8, 8];
            this.pieces = new TextBlock[8, 8];

            DrawBoard();
            DrawInitialPosition();

            this.game = game;
            this.currentPlayer = Player.White;
        }

        public string? GetKingSquare(Player player)
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    string sq = $"{(char)('a' + c)}{8 - r}";
                    string piece = pieces[r, c].Text;
                    if (player == Player.White && piece == "♔")
                        return sq;
                    if (player == Player.Black && piece == "♚")
                        return sq;
                }
            }
            return null;
        }

        private void DrawBoard()
        {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    Rectangle tile = new Rectangle
                    {
                        Width = TileSize,
                        Height = TileSize,
                        Fill = (row + col) % 2 == 0 ? Brushes.Beige : Brushes.SaddleBrown
                    };

                    Canvas.SetLeft(tile, col * TileSize);
                    Canvas.SetTop(tile, row * TileSize);
                    ChessCanvas.Children.Add(tile);
                    tiles[row, col] = tile;

                    TextBlock piece = new TextBlock
                    {
                        Width = TileSize,
                        Height = TileSize,
                        FontSize = TileSize * 0.9,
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
                TryMove(selectedSquare, square);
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

                pieces[toRow, toCol].Text = pieces[fromRow, fromCol].Text;
                pieces[fromRow, fromCol].Text = "";
            });
        }

        private void Highlight(int row, int col, bool on)
        {
            tiles[row, col].Stroke = on ? Brushes.Red : null;
            tiles[row, col].StrokeThickness = on ? 3 : 0;
        }

        public void TryMove(string from, string to)
        {
            if (!game.IsMoveValid(from, to, currentPlayer))
            {
                
                return;
            }
            game.MakeMove(from, to, currentPlayer);
            MovePieceUI(from, to);

            currentPlayer = currentPlayer == Player.White ? Player.Black : Player.White;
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
                    fen += emptyCount.ToString();

                if (row != 7)
                    fen += "/";
            }

            fen += " " + (currentPlayer == Player.White ? "w" : "b");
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

        private void ClearHighlights()
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    Highlight(r, c, false);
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
            return game;
        }

        public bool IsMoveValid(string from, string to, Player player)
        {
            return game.IsMoveValid(from, to, player);
        }

        public void MakeMoveForAI(string from, string to)
        {
            int fromCol = from[0] - 'a';
            int fromRow = 8 - (from[1] - '0');

            int toCol = to[0] - 'a';
            int toRow = 8 - (to[1] - '0');

            string piece = GetPieceAt(fromRow, fromCol);

            SetPieceAt(toRow, toCol,piece);
            SetPieceAt(fromRow, fromCol, "");
        }
    }
}