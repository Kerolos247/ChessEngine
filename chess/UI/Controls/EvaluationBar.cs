using chess.Models;
using System.Windows.Controls;
namespace chess.UI.Controls
{
    public class EvaluationBar
    {

        public double UpdateEvalBarFromStockfish(StockfishAnalysis analysis)
        {
            double percent;

            if (analysis.mate != 0)
            {
                int steps = Math.Min(Math.Abs(analysis.mate), 10);

                if (analysis.mate > 0)
                {

                    percent = 0.995 - ((steps - 1) * 0.015);
                }
                else
                {

                    percent = 0.005 + ((steps - 1) * 0.015);
                }
            }
            else
            {
                percent = NormalizeEval(analysis.eval);
            }

            return percent;
        }
        private double NormalizeEval(double eval)
        {

            double winChance = (Math.Tanh(eval / 4.0) + 1.0) / 2.0;

            return Math.Clamp(winChance, 0.015, 0.985);
        }
      



    }
}
