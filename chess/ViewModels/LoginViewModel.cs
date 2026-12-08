using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using chess.Services;

namespace chess.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly Action _navigateToStart;
        private readonly Action _navigateToRegister;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public LoginViewModel(Action navigateToStart, Action navigateToRegister)
        {
            _navigateToStart = navigateToStart;
            _navigateToRegister = navigateToRegister;
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            string username = Username.Trim();
            string password = Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ErrorMessage = "Please enter both username and password.";
                return;
            }

            ErrorMessage = "Signing in...";

            var result = await BackendService.Instance.LoginAsync(username, password);
            if (result.Succeeded)
            {
                ErrorMessage = string.Empty;
                _navigateToStart();
            }
            else
            {
                ErrorMessage = result.ErrorMessage ?? "Login failed.";
            }
        }

        [RelayCommand]
        private void Register()
        {
            _navigateToRegister();
        }
    }
}
