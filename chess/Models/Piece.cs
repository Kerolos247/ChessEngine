using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chess.Models
{
    public class Piece
    {

        // شكل القطعة (رمز Unicode أو اسم صورة - مثال: "♟", "♜")
        public string Symbol { get; set; }

        // المكان الحالي للقطعة (مثال: "E4")
        public string CurrentPosition { get; set; }

        // سجل الحركات اللي القطعة مشيتها
        public List<string> Moves { get; set; } = new List<string>();

        // المؤشر الحالي في سجل الحركات عشان الـ Undo / Redo
        public int CurrentMoveIndex { get; private set; } = -1;

        // Constructor فاضي
        public Piece() { }

        // Constructor سريع للإنشاء
        public Piece(string symbol, string initialPosition)
        {
           
            Symbol = symbol;
            CurrentPosition = initialPosition;

            // إضافة الموقع الابتدائي كأول حركة في السجل
            AddMove(initialPosition);
        }

        /// <summary>
        /// إضافة حركة جديدة للقطعة
        /// </summary>
        public void AddMove(string newPosition)
        {
            // لو عملنا حركة جديدة بعد ما كنا عاملون Undo، بنلغي الحركات المستقبلية القديمة
            if (CurrentMoveIndex < Moves.Count - 1)
            {
                Moves.RemoveRange(CurrentMoveIndex + 1, Moves.Count - (CurrentMoveIndex + 1));
            }

            Moves.Add(newPosition);
            CurrentMoveIndex = Moves.Count - 1;
            CurrentPosition = newPosition;
        }

        /// <summary>
        /// التراجع عن الحركة الحالية (Undo)
        /// </summary>
        public bool Undo()
        {
            if (CanUndo())
            {
                CurrentMoveIndex--;
                CurrentPosition = Moves[CurrentMoveIndex];
                return true; // تم التراجع بنجاح
            }
            return false; // مفيش حركات نرجع لها
        }

        /// <summary>
        /// إعادة الحركة (Redo)
        /// </summary>
        public bool Redo()
        {
            if (CanRedo())
            {
                CurrentMoveIndex++;
                CurrentPosition = Moves[CurrentMoveIndex];
                return true; // تمت الإعادة بنجاح
            }
            return false; // مفيش حركات قدام
        }

        public bool CanUndo() => CurrentMoveIndex > 0;
        public bool CanRedo() => CurrentMoveIndex < Moves.Count - 1;
    }
}
