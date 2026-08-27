using System.Windows;
using System.Windows.Controls;

namespace chess.UI.Controls
{
    public partial class PromotionWindow : Window
    {
        public char SelectedPiece { get; private set; } = 'Q';

        public PromotionWindow()
        {
            InitializeComponent();
        }

        private void Piece_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string pieceStr)
            {
                SelectedPiece = pieceStr[0];
                DialogResult = true; // يُغلق النافذة ويُرجع true لـ ShowDialog()
            }
        }
    }
}