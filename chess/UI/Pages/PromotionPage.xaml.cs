using System.Windows;
using chess.ViewModels;

namespace chess.UI.Controls
{
    public partial class PromotionWindow : Window
    {
        private readonly PromotionViewModel _viewModel;

        public char SelectedPiece => _viewModel.SelectedPiece;

        public PromotionWindow()
        {
            InitializeComponent();
            _viewModel = new PromotionViewModel(_ =>
            {
                DialogResult = true;
            });
            DataContext = _viewModel;
        }
    }
}
