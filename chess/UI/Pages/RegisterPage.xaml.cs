using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace chess
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;
            string confirm = ConfirmBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                ErrorText.Text = "Please fill in all fields.";
                return;
            }

            if (password != confirm)
            {
                ErrorText.Text = "Passwords do not match!";
                return;
            }

            MessageBox.Show("Account created successfully! You can now login.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

           
            if (this.NavigationService != null)
            {
                this.NavigationService.Navigate(new LoginPage());
            }
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            
            if (this.NavigationService != null)
            {
                this.NavigationService.Navigate(new LoginPage());
            }
        }
    }
}