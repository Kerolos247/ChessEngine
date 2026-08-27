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
                    percent = 0.985 - ((steps - 1) * 0.006);
                }
                else
                {
                    percent = 0.015 + ((steps - 1) * 0.006);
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
           
            double cp = eval * 100.0;

            double winChance = 1.0 / (1.0 + Math.Exp(-0.00368208 * cp));

            return Math.Clamp(winChance, 0.015, 0.985);
        }
    }
}