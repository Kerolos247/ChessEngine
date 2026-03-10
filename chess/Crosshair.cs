using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace chess
{
    internal class Crosshair
    {
        private const int CellSize = 60;
        private const int ArrowYOffset = 10;
        private const int CrosshairMaxOffset = 5;

        
        private int crosshairOffset = 1;
        private int arrowOffset = 1;
        private bool isForward = true;

       
        private readonly Canvas canvas;
        private readonly Image crosshair;
        private readonly Image arrow;

       
        public Image Arrow => arrow;
        public Image CrosshairImage => crosshair;

       
        public Crosshair(Canvas canvas)
        {
            this.canvas = canvas;

            crosshair = CreateImage("Crosshair.png");
            arrow = CreateImage("Arrow.png");

            canvas.Children.Add(crosshair);
            canvas.Children.Add(arrow);
        }

        
        public void MoveCrosshairTo(string square)
        {
            var (col, row) = ParseSquare(square);
            UpdateCrosshairDirection();
            Draw(crosshair,x: col * CellSize + crosshairOffset,y: row * CellSize);
            crosshair.Visibility = Visibility.Visible;
        }

        public void MoveArrowCheckmate(string square)
        {
            var (col, row) = ParseSquare(square);
            UpdateArrowOffset(col * CellSize - 30);
            Draw(arrow,x: arrowOffset,y: row * CellSize + ArrowYOffset);
            arrow.Visibility = Visibility.Visible;
        }

        private Image CreateImage(string fileName)
        {
            return new Image
            {
                Source = new BitmapImage(new Uri($"pack://application:,,,/Images/{fileName}")),
                Width = 40,
                Height = 40,
                Visibility = Visibility.Hidden
            };
        }

        private void Draw(Image image, int x, int y)
        {
            Canvas.SetLeft(image, x+10);
            Canvas.SetTop(image, y);
        }

        private (int col, int row) ParseSquare(string square)
        {
            int col = square[0] - 'a';
            int row = 8 - (square[1] - '0');
            return (col, row);
        }

        private void UpdateCrosshairDirection()
        {
            if (isForward)
            {
                crosshairOffset++;
                if (crosshairOffset >= CrosshairMaxOffset)
                    isForward = false;
            }
            else
            {
                crosshairOffset--;
                if (crosshairOffset <= -CrosshairMaxOffset)
                    isForward = true;
            }
        }

        private void UpdateArrowOffset(int targetX)
        {
            if (arrowOffset < targetX)
                arrowOffset += 20;
            else
                crosshair.Visibility = Visibility.Hidden;
        }
    }
}
