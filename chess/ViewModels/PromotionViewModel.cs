using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace chess.ViewModels
{
    public partial class PromotionViewModel : ObservableObject
    {
        private readonly Action<char> _onPieceSelected;

        [ObservableProperty]
        private char _selectedPiece = 'Q';

        public PromotionViewModel(Action<char> onPieceSelected)
        {
            _onPieceSelected = onPieceSelected;
        }

        [RelayCommand]
        private void SelectPiece(string? pieceStr)
        {
            if (string.IsNullOrEmpty(pieceStr))
            {
                return;
            }

            SelectedPiece = pieceStr[0];
            _onPieceSelected(SelectedPiece);
        }
    }
}
