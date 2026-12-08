using System.Windows;
using System.Windows.Controls;
using chess.ViewModels;

namespace chess
{
    public partial class ChooseLevelAiPage : Page
    {
        public ChooseLevelAiPage(int minutes, int board)
        {
            InitializeComponent();
            DataContext = new ChooseLevelAiViewModel(
                minutes,
                board,
                navigateToMainPage: (selectedMinutes, selectedBoard, selectedDifficulty) =>
                {
                    this.NavigationService?.Navigate(new MainPage(selectedMinutes, selectedBoard, false, selectedDifficulty));
                },
                navigateBack: () =>
                {
                    if (this.NavigationService != null && this.NavigationService.CanGoBack)
                    {
                        this.NavigationService.GoBack();
                    }
                },
                showMessage: message =>
                {
                    MessageBox.Show(message);
                });
        }
    }
}
