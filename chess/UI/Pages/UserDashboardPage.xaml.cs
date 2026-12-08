using System.Windows;
using System.Windows.Controls;
using chess.ViewModels;

namespace chess.UI.Pages
{
    public partial class UserDashboardPage : Page
    {
        private readonly UserDashboardViewModel _viewModel;

        public UserDashboardPage()
        {
            InitializeComponent();
            _viewModel = new UserDashboardViewModel(
                navigateToPuzzle: () =>
                {
                    NavigationService?.Navigate(new PuzzlePage());
                },
                scrollToTop: () =>
                {
                    MatchesScrollViewer.ScrollToTop();
                });
            DataContext = _viewModel;
            Loaded += UserDashboardPage_Loaded;
        }

        private async void UserDashboardPage_Loaded(object sender, RoutedEventArgs e)
        {
            await _viewModel.LoadDashboardDataAsync();
        }
    }
}
