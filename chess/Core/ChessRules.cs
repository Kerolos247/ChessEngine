using chess.Models;
using chess.Services;
using chess.UI.Controls;
using ChessDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace chess.Core
{
    public enum GameStatus
    {
        Check,
        Checkmate,
    }
    public class Result
    {
        public GameStatus Status { get; set; }
        public Player King { get; set; }
    }
    public class ChessRules
    {
        private ChessGame game;
        public ChessHistoryManager historyManager;
        public event Action? OnCheckDetected;
        public event Action? OnCheckmateDetected;
        public event Action? OnCheckCleared;

        public ChessRules(ChessGame game, ChessHistoryManager historyManager)
        {
            this.game = game;
            this.historyManager = historyManager;
        }

        public Result? MakeMove(string from, string to, Player player, char? promotion = null)
        {

            Move Move = new Move(from, to, player, promotion);

            move move1 = new move { From = from, To = to };

            game.MakeMove(Move, true);

            Result? status = CheckGameStatus();

            historyManager.RegisterMove(move1);
            return status;
        }
        private Result? CheckGameStatus()
        {
            Player opponent = game.WhoseTurn;

            if (game.IsCheckmated(opponent))
            {

                OnCheckmateDetected?.Invoke();
                return new Result { Status = GameStatus.Checkmate, King = opponent };
            }

            if (game.IsInCheck(opponent))
            {
                OnCheckDetected?.Invoke();
                return new Result { Status = GameStatus.Check, King = opponent };
            }

            OnCheckCleared?.Invoke();

            return null;
        }

        public bool IsMoveValid(string from, string to, Player player, char? promotion = null)
        {
            Move move = new Move(from, to, player, promotion);
            return game.IsValidMove(move);
        }

        public string GetCurrentFen()
        {
            return game.GetFen();
        }

        public bool IsDraw() => game.IsDraw();

        public Player CurrentPlayer() => game.WhoseTurn;
    }
}
