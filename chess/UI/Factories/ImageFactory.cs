using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Windows.Controls;

namespace chess.UI.Factories
{
    public static class ImageFactory
    {
        public static Image Create(string fileName, double size = 40)
        {
            return new Image
            {
                Source = new BitmapImage(new Uri($"pack://application:,,,/Images/{fileName}")),
                Width = size,
                Height = size,
                Visibility = Visibility.Hidden
            };
        }
    }
}

