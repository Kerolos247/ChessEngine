using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;
using System.Windows.Shapes;

namespace chess.UI.Helpers
{
    public class BoardThemeRenderer
    {
        private readonly Canvas _canvas;
        private const int TileSize = 60;

        public BoardThemeRenderer(Canvas canvas)
        {
            _canvas = canvas;
        }

        public void Render(int boardNumber, Rectangle[,] tiles, TextBlock[,] pieces, MouseButtonEventHandler tileClickHandler)
        {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    Rectangle tile = CreateTileByTheme(boardNumber, row, col);
                    Canvas.SetLeft(tile, col * TileSize);
                    Canvas.SetTop(tile, row * TileSize);
                    _canvas.Children.Add(tile);
                    tiles[row, col] = tile;

                    TextBlock piece = new TextBlock
                    {
                        Width = TileSize,
                        Height = TileSize,
                        FontSize = TileSize * 0.7,
                        FontWeight = FontWeights.Bold,
                        TextAlignment = TextAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    Canvas.SetLeft(piece, col * TileSize);
                    Canvas.SetTop(piece, row * TileSize);
                    _canvas.Children.Add(piece);
                    pieces[row, col] = piece;

                    tile.MouseLeftButtonUp += tileClickHandler;
                    piece.MouseLeftButtonUp += tileClickHandler;
                }
            }
        }

        private Rectangle CreateTileByTheme(int boardNumber, int row, int col)
        {
            Brush lightColor, darkColor;

            switch (boardNumber)
            {
                case 1:
                    lightColor = (Brush)new BrushConverter().ConvertFromString("#FDF5E6");
                    darkColor = (Brush)new BrushConverter().ConvertFromString("#8B4513");
                    break;
                case 2:
                    lightColor = Brushes.Ivory; darkColor = Brushes.Firebrick;
                    break;
                case 3:
                    lightColor = Brushes.Bisque; darkColor = Brushes.ForestGreen;
                    break;
                default:
                    lightColor = Brushes.LightBlue; darkColor = Brushes.SteelBlue;
                    break;
            }

            return new Rectangle
            {
                Width = TileSize,
                Height = TileSize,
                Fill = (row + col) % 2 == 0 ? lightColor : darkColor
            };
        }
    }
}

