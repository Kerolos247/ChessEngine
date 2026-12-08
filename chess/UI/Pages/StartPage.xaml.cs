using System.Windows.Controls;
using chess.UI.Pages;
using chess.ViewModels;

namespace chess
{
    public partial class StartPage : Page
    {
        public StartPage()
        {
            InitializeComponent();
            DataContext = new StartViewModel(
                navigateToPlay: () =>
                {
                    this.NavigationService?.Navigate(new PlayPage());
                },
                navigateToProfile: () =>
                {
                    ContentFrame.Navigate(new UserDashboardPage());
                },
                navigateToPuzzles: () =>
                {
                    ContentFrame.Navigate(new PuzzlePage());
                });
            ContentFrame.Navigate(new UserDashboardPage());
        }
    }
}
