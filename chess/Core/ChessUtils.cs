using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chess.Core
{
    public static class ChessUtils
    {
        public static bool IsWhitePiece(string piece)
        {
            if (string.IsNullOrEmpty(piece)) return false;

            return piece == "♙" || piece == "♖" || piece == "♘" ||
                   piece == "♗" || piece == "♕" || piece == "♔";
        }
    }
}

