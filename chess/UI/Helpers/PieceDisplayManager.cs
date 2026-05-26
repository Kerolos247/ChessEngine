using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using chess.Core;
using ChessDotNet;

namespace chess.UI.Helpers
{
    public class PieceDisplayManager
    {
        private readonly TextBlock[,] _pieces;
        private readonly Canvas _canvas;

        public PieceDisplayManager(TextBlock[,] pieces, Canvas canvas)
        {
            _pieces = pieces;
            _canvas = canvas;
        }

        public void DrawInitialPosition()
        {
            string[] whiteBack = { "♖", "♘", "♗", "♕", "♔", "♗", "♘", "♖" };
            string[] blackBack = { "♜", "♞", "♝", "♛", "♚", "♝", "♞", "♜" };

            for (int i = 0; i < 8; i++)
            {
                _pieces[7, i].Text = whiteBack[i];
                _pieces[6, i].Text = "♙";
                _pieces[1, i].Text = "♟";
                _pieces[0, i].Text = blackBack[i];
            }
        }

        public string GetPieceAt(int row, int col)
        {
            if (row < 0 || row >= 8 || col < 0 || col >= 8 || _pieces[row, col] == null)
                return "";

            string text = "";
            _canvas.Dispatcher.Invoke(() => text = _pieces[row, col].Text);
            return text;
        }

        public void SetPieceAt(int row, int col, string text)
        {
            if (row < 0 || row >= 8 || col < 0 || col >= 8 || _pieces[row, col] == null)
                return;

            _canvas.Dispatcher.Invoke(() => _pieces[row, col].Text = text);
        }

        public void MovePieceUI(string from, string to)
        {
            _canvas.Dispatcher.Invoke(() =>
            {
                var (fromRow, fromCol) = ChessCoordinates.FromSquare(from);
                var (toRow, toCol) = ChessCoordinates.FromSquare(to);

                string piece = _pieces[fromRow, fromCol].Text;


                HandleCastlingUI(piece, from, to);

                _pieces[toRow, toCol].Text = piece;
                _pieces[fromRow, fromCol].Text = "";
            });
        }

        private void HandleCastlingUI(string piece, string from, string to)
        {
            if (piece == "♔" && from == "e1" && to == "g1") { _pieces[7, 5].Text = _pieces[7, 7].Text; _pieces[7, 7].Text = ""; }
            else if (piece == "♔" && from == "e1" && to == "c1") { _pieces[7, 3].Text = _pieces[7, 0].Text; _pieces[7, 0].Text = ""; }
            else if (piece == "♚" && from == "e8" && to == "g8") { _pieces[0, 5].Text = _pieces[0, 7].Text; _pieces[0, 7].Text = ""; }
            else if (piece == "♚" && from == "e8" && to == "c8") { _pieces[0, 3].Text = _pieces[0, 0].Text; _pieces[0, 0].Text = ""; }
        }

        public string BoardToFEN(Player currentPlayer)
        {
            string fen = "";
            for (int row = 0; row < 8; row++)
            {
                int emptyCount = 0;
                for (int col = 0; col < 8; col++)
                {
                    string piece = _pieces[row, col].Text;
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
                if (emptyCount > 0) fen += emptyCount.ToString();
                if (row != 7) fen += "/";
            }

            fen += (currentPlayer == Player.White) ? " w" : " b";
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
    }
}
