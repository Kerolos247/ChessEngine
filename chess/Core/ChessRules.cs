using chess.UI.Controls;
using ChessDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chess.Core
{
    public class ChessRules
    {
        private ChessGame game;
        private readonly BoardUI boardUI;
        public event Action? OnCheckDetected;
        public event Action? OnCheckmateDetected;
        public event Action? OnCheckCleared;
        public ChessRules(BoardUI boardUI)
        {
            game = new ChessGame();
            this.boardUI = boardUI;
        }
        public void MakeMove(string from, string to, Player player)
        {
            Move move = new Move(from, to, player);
            game.MakeMove(move, true);
            CheckGameStatus();
        }
        private void CheckGameStatus()
        {
            Player opponent = game.WhoseTurn;

            if (game.IsCheckmated(opponent))
            {
               
                OnCheckmateDetected?.Invoke();
                return;
            }

            if (game.IsInCheck(opponent))
            {
               
                OnCheckDetected?.Invoke();
            }
            else
            {
                OnCheckCleared?.Invoke();
            }
        }
        public bool IsMoveValid(string from, string to, Player player)
        {
            Move move = new Move(from, to, player);
            return game.IsValidMove(move);
        }
        public bool IsInCheck(Player player) => game.IsInCheck(player);

        public bool IsCheckMate(Player player)
        {

            return game.IsCheckmated(player);
        }

        public bool IsDraw() => game.IsDraw();

        public Player CurrentPlayer() => game.WhoseTurn;

    }

}