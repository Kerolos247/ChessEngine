using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace chess
{
    public class TimeMangment
    {
        private int whiteTime;
        private int blackTime;
        public TimeMangment(int minutes)
        {
            whiteTime = minutes*60;
            blackTime = minutes*60;
        }
        public string GetFormattedTimeWhite()
            =>TimeSpan.FromSeconds(this.whiteTime).ToString(@"mm\:ss");
        
        public string GetFormattedTimeBlack()
            =>TimeSpan.FromSeconds(this.blackTime).ToString(@"mm\:ss");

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
        {
            if (whiteTime <= 0 || blackTime <= 0)
            {
               return true;
            }
            return false;
        }


        private string? GetWinner()
        {
            if (whiteTime <= 0)
                return "Black";
            else if (blackTime <= 0)
                return "White";

            return null;
        }

        public void HappyToWinner()
        {
            string? winner = GetWinner();
            if (winner != null)
            {
                MessageBox.Show($"{winner} wins on time!");
            }
        }




    }
}
