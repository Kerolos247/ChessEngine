using System.Windows;
using System.Windows.Controls;
using chess.ViewModels;

namespace chess
{
    public partial class LoginPage : Page
    {
        private readonly LoginViewModel _viewModel;

        public LoginPage()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel(
                navigateToStart: () =>
                {
                    if (this.NavigationService != null)
                    {
                        this.NavigationService.Navigate(new StartPage());
                    }
                },
                navigateToRegister: () =>
                {
                    if (this.NavigationService != null)
                    {
                        this.NavigationService.Navigate(new RegisterPage());
                    }
                });
            DataContext = _viewModel;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.Password = PasswordBox.Password;
        }
    }
}
