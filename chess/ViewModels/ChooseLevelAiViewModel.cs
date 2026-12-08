using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using chess.Enum;

namespace chess.ViewModels
{
    public partial class ChooseLevelAiViewModel : ObservableObject
    {
        private readonly Action<int, int, AILevel> _navigateToMainPage;
        private readonly Action _navigateBack;
        private readonly Action<string>? _showMessage;

        [ObservableProperty]
        private int _minutes;

        [ObservableProperty]
        private int _board;

        [ObservableProperty]
        private AILevel _selectedDifficulty = AILevel.None;

        public ChooseLevelAiViewModel(
            int minutes,
            int board,
            Action<int, int, AILevel> navigateToMainPage,
            Action navigateBack,
            Action<string>? showMessage = null)
        {
            _minutes = minutes;
            _board = board;
            _navigateToMainPage = navigateToMainPage;
            _navigateBack = navigateBack;
            _showMessage = showMessage;
        }

        [RelayCommand]
        private void SelectLevel(string? levelName)
        {
            if (string.IsNullOrWhiteSpace(levelName))
            {
                return;
            }

            if (System.Enum.TryParse<AILevel>(levelName, true, out AILevel parsedLevel))
            {
                SelectedDifficulty = parsedLevel;
            }
        }

        [RelayCommand]
        private void Next()
        {
            if (SelectedDifficulty == AILevel.None)
            {
                _showMessage?.Invoke("" + SelectedDifficulty);
                return;
            }

            _navigateToMainPage(Minutes, Board, SelectedDifficulty);
        }

        [RelayCommand]
        private void Back()
        {
            _navigateBack();
        }
    }
}
