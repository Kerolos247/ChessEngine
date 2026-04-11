using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ChessDotNet;

namespace chess.Core
{
    public class TimeManagement
    {
        private int whiteTime;
        private int blackTime;
        public TimeManagement(int minutes)
        {
            whiteTime = minutes * 60;
            blackTime = minutes * 60;
        }
        public string GetFormattedTimeWhite()
            => TimeSpan.FromSeconds(whiteTime).ToString(@"mm\:ss");

        public string GetFormattedTimeBlack()
            => TimeSpan.FromSeconds(blackTime).ToString(@"mm\:ss");

        public void DecreaseWhiteTime()
        {
            if (whiteTime > 0)
                whiteTime--;
        }
        public void DecreaseBlackTime()
        {
            if (blackTime > 0)
                blackTime--;

        }
        public int GetWhiteTime() => whiteTime;
        public int GetBlackTime() => blackTime;

        public bool IsTimeOver()
            => whiteTime <= 0 || blackTime <= 0;


        public Player? GetWinner()
        {
            if (whiteTime <= 0)
                return Player.Black;
            else if (blackTime <= 0)
                return Player.White;

            return null;
        }





    }
}
