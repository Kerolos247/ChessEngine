using System.Windows;
using System.Windows.Controls; 
using System.Windows.Media;
using System.Windows.Shapes;

namespace chess.UI.Controls
{
    public class BoardOverlay
    {
        private Point? arrowStart;
        private Line? currentArrow;
        public BoardOverlay()
        {
            arrowStart = null;
            currentArrow = null;
        }
        public void SetArrowStart(Point point)
        {
            arrowStart = point;
        }
        public void SetCurrentArrow(Line currentArrow)
        {
            this.currentArrow = currentArrow;

        }
        public Line CreateLine()
        {
            if (!arrowStart.HasValue) return null;

            var line = new Line
            {
                Stroke = Brushes.Red,
                StrokeThickness = 4,
                X1 = arrowStart.Value.X,
                Y1 = arrowStart.Value.Y,
                X2 = arrowStart.Value.X,
                Y2 = arrowStart.Value.Y,
                IsHitTestVisible = false,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            return line;
        }
        public void UpdateLine(Point currentPos)
        {
            if (currentArrow != null)
            {
                currentArrow.X2 = currentPos.X;
                currentArrow.Y2 = currentPos.Y;
            }
        }
        public Polygon? DrawArrowHead()
        {
            if (currentArrow == null)
                return null;

            double gridSize = 60;


            double Center(double val) => (Math.Floor(val / gridSize) * gridSize) + (gridSize / 2);


            double x1 = Center(currentArrow.X1);
            double y1 = Center(currentArrow.Y1);
            double x2 = Center(currentArrow.X2);
            double y2 = Center(currentArrow.Y2);


            double angle = Math.Atan2(y2 - y1, x2 - x1);

            double length = 15;
            double angleOffset = Math.PI / 6;


            Point p1 = new Point(
                x2 - length * Math.Cos(angle - angleOffset),
                y2 - length * Math.Sin(angle - angleOffset));

            Point p2 = new Point(
                x2 - length * Math.Cos(angle + angleOffset),
                y2 - length * Math.Sin(angle + angleOffset));


            Polygon arrowHead = new Polygon
            {
                Fill = Brushes.Red,
                IsHitTestVisible = false,
                Points = new PointCollection
                {
                    new Point(x2, y2),
                    p1,
                    p2
                }
            };


            currentArrow.X1 = x1;
            currentArrow.Y1 = y1;
            currentArrow.X2 = x2;
            currentArrow.Y2 = y2;

            return arrowHead;
        }
        public void Restart()
        {
            arrowStart = null;
            currentArrow = null;
        }
        public Point? GetArrowStart() => arrowStart;
        public Line? GetCurrentArrow() => currentArrow;
    }
}
