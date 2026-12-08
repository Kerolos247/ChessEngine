using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using chess.Services;

namespace chess.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly Action _navigateToStart;
        private readonly Action _navigateToLogin;
        private readonly Action<string, string> _showSuccess;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _confirmPassword = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public RegisterViewModel(
            Action navigateToStart,
            Action navigateToLogin,
            Action<string, string> showSuccess)
        {
            _navigateToStart = navigateToStart;
            _navigateToLogin = navigateToLogin;
            _showSuccess = showSuccess;
        }

        [RelayCommand]
        private async Task RegisterAsync()
        {
            string username = Username.Trim();
            string email = Email.Trim();
            string password = Password;
            string confirm = ConfirmPassword;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                ErrorMessage = "Please fill in all fields.";
                return;
            }

            if (password != confirm)
            {
                ErrorMessage = "Passwords do not match!";
                return;
            }

            ErrorMessage = "Creating account...";

            var result = await BackendService.Instance.SignupAsync(username, email, password);
            if (!result.Succeeded)
            {
                ErrorMessage = result.ErrorMessage ?? "Signup failed.";
                return;
            }

            _showSuccess("Account created successfully!", "Success");
            _navigateToStart();
        }

        [RelayCommand]
        private void BackToLogin()
        {
            _navigateToLogin();
        }
    }
}
