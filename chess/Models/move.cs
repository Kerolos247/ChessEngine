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

        // --- الترقية ---
        // مثال: "q", "r", "b", "n" (أو اسم القطعة كامل)
        public string? Promotion { get; set; }

        // --- عمليات الأكل (Capture) ---
        // بتحدد هل الحركة فيها أكل ولا لا
        public bool IsCapture { get; set; }

        // القطعة اللي اتأكلت (لو مفيش أكل بتبقى null)
        // مثال: "p", "n", "b", "r", "q"
        public string? CapturedPiece { get; set; }


        public string PlacePiece { get; set; }

        // --- الحركات الخاصة (Special Moves) ---
        // التبييض (Castling): هل هي تبييض قصير أو طويل؟
        public bool IsCastling { get; set; }

        // الأكل بالمرور (En Passant)
        public bool IsEnPassant { get; set; }

        // --- حالة اللعبة بعد الحركة (Game State) ---
        // هل الحركة دي عملت كش؟
        public bool IsCheck { get; set; }

        public Player King { get; set; }

        // هل الحركة دي عملت كش مات؟
        public bool IsCheckmate { get; set; }

        // --- بيانات إضافية مفيدة (Optional) ---
        // القطعة اللي اتحركت نفسها (بتسهل الـ Undo والـ Notation)
        public string Piece { get; set; } = string.Empty;

        // تدوين الحركة القياسي (SAN - Standard Algebraic Notation)
        // مثال: "Nf3", "e4", "Qxd5+", "O-O"
        public string? Notation { get; set; }
    }
}
