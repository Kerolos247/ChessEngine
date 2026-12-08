using System.Windows;
using System.Windows.Controls;
using chess.ViewModels;

namespace chess
{
    public partial class RegisterPage : Page
    {
        private readonly RegisterViewModel _viewModel;

        public RegisterPage()
        {
            InitializeComponent();
            _viewModel = new RegisterViewModel(
                navigateToStart: () =>
                {
                    if (this.NavigationService != null)
                    {
                        this.NavigationService.Navigate(new StartPage());
                    }
                },
                navigateToLogin: () =>
                {
                    if (this.NavigationService != null)
                    {
                        this.NavigationService.Navigate(new LoginPage());
                    }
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
