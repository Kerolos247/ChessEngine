using ChessDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chess.Models
{
    public class move
    {
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;

        public string? Promotion { get; set; }

        public bool IsCapture { get; set; }

        public string? CapturedPiece { get; set; }

        public string PlacePiece { get; set; }

        public bool IsCastling { get; set; }

        public bool IsEnPassant { get; set; }

        public bool IsCheck { get; set; }

        public Player King { get; set; }

        public bool IsCheckmate { get; set; }

        public string Piece { get; set; } = string.Empty;

        public string? Notation { get; set; }
    }
}

