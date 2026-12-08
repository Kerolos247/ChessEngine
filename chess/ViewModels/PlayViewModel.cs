using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace chess.ViewModels
{
    public partial class PlayViewModel : ObservableObject
    {
        private readonly Action _navigateToPlayBot;
        private readonly Action _navigateToPlayFriend;
        private readonly Action _navigateToPlayCoach;
        private readonly Action _navigateToPlayOnline;

        [ObservableProperty]
        private bool _isMainMenuVisible = true;

        public PlayViewModel(
            Action navigateToPlayBot,
            Action navigateToPlayFriend,
            Action navigateToPlayCoach,
            Action navigateToPlayOnline)
        {
            _navigateToPlayBot = navigateToPlayBot;
            _navigateToPlayFriend = navigateToPlayFriend;
            _navigateToPlayCoach = navigateToPlayCoach;
            _navigateToPlayOnline = navigateToPlayOnline;
        }

        [RelayCommand]
        private void PlayBot()
        {
            IsMainMenuVisible = false;
            _navigateToPlayBot();
        }

        [RelayCommand]
        private void PlayFriend()
        {
            IsMainMenuVisible = false;
            _navigateToPlayFriend();
        }

        [RelayCommand]
        private void PlayCoach()
        {
            IsMainMenuVisible = false;
            _navigateToPlayCoach();
        }

        [RelayCommand]
        private void PlayOnline()
        {
            IsMainMenuVisible = false;
            _navigateToPlayOnline();
        }
    }
}
