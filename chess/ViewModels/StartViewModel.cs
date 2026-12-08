using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace chess.ViewModels
{
    public partial class StartViewModel : ObservableObject
    {
        private readonly Action _navigateToPlay;
        private readonly Action _navigateToProfile;
        private readonly Action _navigateToPuzzles;

        public StartViewModel(
            Action navigateToPlay,
            Action navigateToProfile,
            Action navigateToPuzzles)
        {
            _navigateToPlay = navigateToPlay;
            _navigateToProfile = navigateToProfile;
            _navigateToPuzzles = navigateToPuzzles;
        }

        [RelayCommand]
        private void Play()
        {
            _navigateToPlay();
        }

        [RelayCommand]
        private void Profile()
        {
            _navigateToProfile();
        }

        [RelayCommand]
        private void Puzzles()
        {
            _navigateToPuzzles();
        }
    }
}
