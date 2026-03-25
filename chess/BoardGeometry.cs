using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using ChessDotNet;

namespace chess
{
    public static class BoardGeometry
    {
       
        public static (int x, int y) SquareToCanvas(string square)
        {
            int col = square[0] - 'a';
            int row = 8 - (square[1] - '0');
            return (col, row);
        }
        public static string? GetKingSquare(Player player, TextBlock[,] blocks)
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    string sq = $"{(char)('a' + c)}{8 - r}";
                    string piece = blocks[r, c].Text;
                    if (player == Player.White && piece == "♔")
                        return sq;
                    if (player == Player.Black && piece == "♚")
                        return sq;
                }
            }
            return null;
        }
    }
}
