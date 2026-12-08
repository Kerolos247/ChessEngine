using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chess.Models
{
    public class Piece
    {

        public string Symbol { get; set; }

        public string CurrentPosition { get; set; }

        public List<string> Moves { get; set; } = new List<string>();

        public int CurrentMoveIndex { get; private set; } = -1;

        public Piece() { }

        public Piece(string symbol, string initialPosition)
        {

            Symbol = symbol;
            CurrentPosition = initialPosition;

            AddMove(initialPosition);
        }

        public void AddMove(string newPosition)
        {
            if (CurrentMoveIndex < Moves.Count - 1)
            {
                Moves.RemoveRange(CurrentMoveIndex + 1, Moves.Count - (CurrentMoveIndex + 1));
            }

            Moves.Add(newPosition);
            CurrentMoveIndex = Moves.Count - 1;
            CurrentPosition = newPosition;
        }

        public bool Undo()
        {
            if (CanUndo())
            {
                CurrentMoveIndex--;
                CurrentPosition = Moves[CurrentMoveIndex];
                return true;
            }
            return false;
        }

        public bool Redo()
        {
            if (CanRedo())
            {
                CurrentMoveIndex++;
                CurrentPosition = Moves[CurrentMoveIndex];
                return true;
            }
            return false;
        }

        public bool CanUndo() => CurrentMoveIndex > 0;
        public bool CanRedo() => CurrentMoveIndex < Moves.Count - 1;
    }
}

