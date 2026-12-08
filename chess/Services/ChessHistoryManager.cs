using System.Collections.Generic;
using System.Windows;
using chess.Models;

namespace chess.Services
{
    public class ChessHistoryManager
    {
        private readonly Stack<move> _historyStack = new();
        private readonly Stack<move> _redoStack = new();

        public bool CanUndo => _historyStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public void RegisterMove(move moveModel)
        {
            _historyStack.Push(moveModel);
            _redoStack.Clear();
        }

        public move? PopUndo()
        {
            if (!CanUndo) return null;

            var moveModel = _historyStack.Pop();
            _redoStack.Push(moveModel);
            return moveModel;
        }
        public move? PopUndoa7a()
        {
            if (!CanUndo) return null;

            var moveModel = _historyStack.Pop();

            return moveModel;
        }

        public move? PeekUndo()
        {
            if (!CanUndo) return null;
            return _historyStack.Peek();
        }
        public move? PopRedo()
        {
            if (!CanRedo) return null;

            var moveModel = _redoStack.Pop();
            _historyStack.Push(moveModel);
            return moveModel;
        }

        public IEnumerable<move> GetHistory() => _historyStack;
    }
}
