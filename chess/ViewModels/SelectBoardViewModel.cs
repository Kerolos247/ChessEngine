using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using chess.Models;

namespace chess.ViewModels
{
    public partial class SelectBoardViewModel : ObservableObject
    {
        private readonly bool _isAi;
        private readonly bool _isOnlineGame;
        private readonly bool _isCoach;
        private readonly bool _isFriend;

        private readonly Action _navigateToCreateRoom;
        private readonly Action<int, int> _navigateToCoachGame;
        private readonly Action<int, int> _navigateToChooseAiLevel;
        private readonly Action<int, int> _navigateToFriendGame;
        private readonly Action _navigateBack;
        private readonly Action<string> _showMessage;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasSelection))]
        private int _selectedBoardNumber = -1;

        [ObservableProperty]
        private string _boardImage1 = "pack://application:,,,/Images/1.png";

        [ObservableProperty]
        private string _boardImage2 = "pack://application:,,,/Images/2.png";

        [ObservableProperty]
        private string _boardImage3 = "pack://application:,,,/Images/3.png";

        [ObservableProperty]
        private string _boardImage4 = "pack://application:,,,/Images/4.png";

        public bool HasSelection => SelectedBoardNumber != -1;

        public SelectBoardViewModel(
            bool isAi,
            bool isOnlineGame,
            bool isCoach,
            bool isFriend,
            Action navigateToCreateRoom,
            Action<int, int> navigateToCoachGame,
            Action<int, int> navigateToChooseAiLevel,
            Action<int, int> navigateToFriendGame,
            Action navigateBack,
            Action<string> showMessage)
        {
            _isAi = isAi;
            _isOnlineGame = isOnlineGame;
            _isCoach = isCoach;
            _isFriend = isFriend;
            _navigateToCreateRoom = navigateToCreateRoom;
            _navigateToCoachGame = navigateToCoachGame;
            _navigateToChooseAiLevel = navigateToChooseAiLevel;
            _navigateToFriendGame = navigateToFriendGame;
            _navigateBack = navigateBack;
            _showMessage = showMessage;
        }

        [RelayCommand]
        private void SelectBoard(string? indexText)
        {
            if (string.IsNullOrWhiteSpace(indexText))
            {
                return;
            }

            if (int.TryParse(indexText, out int index))
            {
                SelectedBoardNumber = index;
            }
        }

        [RelayCommand]
        private void ConfirmSelection()
        {
            if (SelectedBoardNumber == -1)
            {
                _showMessage("من فضلك اختر لوحة أولاً!");
                return;
            }

            GameSettingsPlayOffline.SelectedBoard = SelectedBoardNumber;

            if (_isOnlineGame)
            {
                _navigateToCreateRoom();
                return;
            }

            if (_isCoach)
            {
                _navigateToCoachGame(GameSettingsPlayOffline.SelectedTime, GameSettingsPlayOffline.SelectedBoard);
                return;
            }

            if (_isAi)
            {
                _navigateToChooseAiLevel(GameSettingsPlayOffline.SelectedTime, GameSettingsPlayOffline.SelectedBoard);
                return;
            }

            _navigateToFriendGame(GameSettingsPlayOffline.SelectedTime, GameSettingsPlayOffline.SelectedBoard);
        }

        [RelayCommand]
        private void Back()
        {
            _navigateBack();
        }
    }
}
