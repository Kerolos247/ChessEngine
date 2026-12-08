using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using chess.Models;

namespace chess.ViewModels
{
    public partial class PlayFriendOfflineViewModel : ObservableObject
    {
        private readonly Action<int, bool, bool, bool, bool> _navigateToSelectBoard;
        private readonly Action _navigateBack;

        [ObservableProperty]
        private int _selectedTime = 10;

        [ObservableProperty]
        private string _selectedTimeKey = string.Empty;

        [ObservableProperty]
        private bool _isAi;

        [ObservableProperty]
        private bool _isOnlineGame;

        [ObservableProperty]
        private bool _isCoach;

        [ObservableProperty]
        private bool _isFriend;

        public PlayFriendOfflineViewModel(
            bool isAi,
            bool isOnlineGame,
            bool isCoach,
            bool isFriend,
            Action<int, bool, bool, bool, bool> navigateToSelectBoard,
            Action navigateBack)
        {
            _isAi = isAi;
            _isOnlineGame = isOnlineGame;
            _isCoach = isCoach;
            _isFriend = isFriend;
            _navigateToSelectBoard = navigateToSelectBoard;
            _navigateBack = navigateBack;
        }

        [RelayCommand]
        private void SelectTime(string? timeValue)
        {
            if (string.IsNullOrWhiteSpace(timeValue))
            {
                return;
            }

            if (int.TryParse(timeValue, out int parsedMinutes))
            {
                SelectedTime = parsedMinutes;
                SelectedTimeKey = timeValue;
                GameSettingsPlayOffline.SelectedTime = parsedMinutes;
            }
        }

        [RelayCommand]
        private void Next()
        {
            _navigateToSelectBoard(SelectedTime, IsAi, IsOnlineGame, IsCoach, IsFriend);
        }

        [RelayCommand]
        private void Back()
        {
            _navigateBack();
        }
    }
}
