//using chess.Models;
//using chess.Services;
//using chess.UI.Controls;
//using ChessDotNet;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows;

//namespace chess.Core
//{
//    public class ChessRules
//    {
//        private ChessGame game;
//        public ChessHistoryManager historyManager;
//        public event Action? OnCheckDetected;
//        public event Action? OnCheckmateDetected;
//        public event Action? OnCheckCleared;
//        public ChessRules(ChessGame game, ChessHistoryManager historyManager)
//        {
//            this.game = game;
//            this.historyManager = historyManager;
//        }
//        public void MakeMove(string from, string to, Player player)
//        {

//            Move Move = new Move(from, to, player);

//            move move1 = new move { From = from, To = to };


//            game.MakeMove(Move, true);
//            CheckGameStatus(ref move1);

//            historyManager.RegisterMove(move1);



//        }
//        private void CheckGameStatus(ref move move)
//        {
//            Player opponent = game.WhoseTurn;


//            // 1. فحص كش مات (Checkmate)
//            if (game.IsCheckmated(opponent))
//            {
//                move.IsCheckmate = true;
//                move.King = opponent;

//                OnCheckmateDetected?.Invoke();
//                return;
//            }

//            // 2. فحص الكش العادي (Check)
//            if (game.IsInCheck(opponent))
//            {
//                move.IsCheck = true;
//                move.King = opponent;

//                OnCheckDetected?.Invoke();
//                return;
//            }

//            // 3. حالة عدم وجود كش
//            OnCheckCleared?.Invoke();
//        }

//        public bool IsMoveValid(string from, string to, Player player)
//        {
//            Move move = new Move(from, to, player);
//            return game.IsValidMove(move);
//        }
//        public string GetCurrentFen()
//        {
//            return game.GetFen();
//        }
//        public bool IsDraw() => game.IsDraw();

//        public Player CurrentPlayer() => game.WhoseTurn;

//    }

//}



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

        // أضفنا promotion كـ optional parameter
        public void MakeMove(string from, string to, Player player, char? promotion = null)
        {
            // إرسال قطعة الترقية للـ Move الخاص بـ ChessDotNet
            Move Move = new Move(from, to, player, promotion);

            move move1 = new move { From = from, To = to };

            game.MakeMove(Move, true);
            CheckGameStatus(ref move1);

            historyManager.RegisterMove(move1);
        }

        private void CheckGameStatus(ref move move)
        {
            Player opponent = game.WhoseTurn;

            // 1. فحص كش مات (Checkmate)
            if (game.IsCheckmated(opponent))
            {
                move.IsCheckmate = true;
                move.King = opponent;

                OnCheckmateDetected?.Invoke();
                return;
            }

            // 2. فحص الكش العادي (Check)
            if (game.IsInCheck(opponent))
            {
                move.IsCheck = true;
                move.King = opponent;

                OnCheckDetected?.Invoke();
                return;
            }

            // 3. حالة عدم وجود كش
            OnCheckCleared?.Invoke();
        }

        // تحديث IsMoveValid لتستقبل قطعة الترقية أيضاً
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