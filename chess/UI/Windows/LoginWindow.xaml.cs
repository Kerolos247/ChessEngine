using System.Windows;

namespace chess
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
           
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;

            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
              
                StartWindow mainWindow = new StartWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                ErrorText.Text = "Please enter both username and password.";
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }
    }
}