using System.Windows;
using System.Windows.Controls;
using chess.ViewModels;

namespace chess.UI.Pages
{
    public partial class SignupPage : Page
    {
        private readonly SignupViewModel _viewModel;

        public SignupPage()
        {
            InitializeComponent();
            _viewModel = new SignupViewModel(
                navigateToStart: () =>
                {
                    NavigationService?.Navigate(new StartPage());
                },
                navigateToLogin: () =>
                {
                    NavigationService?.Navigate(new LoginPage());
                },
                showSuccess: (message, title) =>
                {
                    MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
                });
            DataContext = _viewModel;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.Password = PasswordBox.Password;
        }

        private void ConfirmBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.ConfirmPassword = ConfirmBox.Password;
        }
    }
}
