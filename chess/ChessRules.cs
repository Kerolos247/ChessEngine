using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChessDotNet;

namespace chess
{
    public class ChessRules
    {
        private ChessGame game;
        public ChessRules()
        {
            game = new ChessGame();
        }
        public void MakeMove(string from, string to, Player player)
        {
            Move move = new Move(from, to, player);
            game.MakeMove(move, true);
        }
        public bool IsMoveValid(string from, string to, Player player)
        {
            Move move = new Move(from, to, player);
            return game.IsValidMove(move);
        }
        public bool IsInCheck(Player player)=>game.IsInCheck(player);

        public bool IsCheckMate(Player player)
        { 
            
            return game.IsCheckmated(player);
        }
       
        public bool IsDraw()=>game.IsDraw();
        
        public Player CurrentPlayer()=>game.WhoseTurn;

    }

}