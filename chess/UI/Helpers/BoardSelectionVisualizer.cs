using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Shapes;

namespace chess.UI.Helpers
{
    public class BoardSelectionVisualizer
    {
        private readonly Rectangle[,] _tiles;
        public string SelectedSquare { get; set; } = null;

        public BoardSelectionVisualizer(Rectangle[,] tiles)
        {
            _tiles = tiles;
        }

        public void Highlight(int row, int col, bool on)
        {
            if (on)
            {
                _tiles[row, col].Stroke = Brushes.Red;
                _tiles[row, col].StrokeThickness = 3;
            }
            else
            {
                _tiles[row, col].Stroke = null;
                _tiles[row, col].StrokeThickness = 0;
            }
        }

        public void ClearHighlights()
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Highlight(r, c, false);
                }
            }
        }
    }
}

