using System.Windows;

namespace chess
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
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

           
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}