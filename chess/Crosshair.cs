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
        private readonly Image crosshair;
        private readonly Image arrow;

       
        public Image Arrow => arrow;
        public Image CrosshairImage => crosshair;

       
        public Crosshair(Canvas canvas)
        {
            crosshair =ImageFactory.Create("Crosshair.png");
            arrow =ImageFactory.Create("Arrow.png");

            canvas.Children.Add(crosshair);
            canvas.Children.Add(arrow);
        }


        public void MovementCrosshair(string square)
        {
            
            var (col, row) = BoardGeometry.SquareToCanvas(square);
            MoveCrosshair();
            Draw(crosshair, x: col * CellSize + crosshairOffset, y: row * CellSize);
            crosshair.Visibility = Visibility.Visible;
        }
        public void HideCrosshair()
        {
            CrosshairImage.Visibility = Visibility.Hidden;
            Arrow.Visibility = Visibility.Hidden;
        }
        public void MovementArrow(string square)
        {
           
            var (col, row) = BoardGeometry.SquareToCanvas(square);
            MoveArrow(col * CellSize - 30);
            Draw(arrow,x: arrowOffset,y: row * CellSize + ArrowYOffset);
            arrow.Visibility = Visibility.Visible;
        }
        private void Draw(Image image, int x, int y)
        {
            Canvas.SetLeft(image, x+10);
            Canvas.SetTop(image, y);
        }
        private void MoveCrosshair()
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

        private void MoveArrow(int targetX)
        {
            if (arrowOffset < targetX)
                arrowOffset += 20;
            else
                crosshair.Visibility = Visibility.Hidden;
        }
    }
}
