using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using chess.Core;
using chess.UI.Factories;

namespace chess.UI.Effects
{
    public class Crosshair
    {
        private const int CellSize = 60;
        private const int ArrowYOffset = 10;
        private const int CrosshairMaxOffset = 5;

        // ===== Added constants only =====
        private const int InitialOffset = 1;
        private const int ArrowResetPosition = -30;
        private const int ArrowStep = 20;
        private const int CanvasPadding = 10;

        private int crosshairOffset = InitialOffset;
        private int arrowOffset = InitialOffset;
        private bool isForward = true;
        private readonly Image crosshair;
        private readonly Image arrow;

        public Image Arrow => arrow;
        public Image CrosshairImage => crosshair;

        public Crosshair(Canvas canvas)
        {
            crosshair = ImageFactory.Create("Crosshair.png");
            arrow = ImageFactory.Create("Arrow.png");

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
            Draw(arrow, x: arrowOffset, y: row * CellSize + ArrowYOffset);
            arrow.Visibility = Visibility.Visible;
        }

        private void Draw(Image image, int x, int y)
        {
            Canvas.SetLeft(image, x + CanvasPadding);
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
                arrowOffset += ArrowStep;
            else
                crosshair.Visibility = Visibility.Hidden;
        }
    }
}
