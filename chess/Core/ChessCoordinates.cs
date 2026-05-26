using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chess.Core
{
    public static class ChessCoordinates
    {
        public static string ToSquare(int row, int col)
        {
            return $"{(char)('a' + col)}{8 - row}";
        }

        public static (int row, int col) FromSquare(string square)
        {
            int col = square[0] - 'a';
            int row = 8 - (square[1] - '0');
            return (row, col);
        }
    }
}
