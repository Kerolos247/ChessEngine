using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace chess
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            //this.ShowsNavigationUI = false;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;

            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                
                if (this.NavigationService != null)
                {
                    this.NavigationService.Navigate(new StartPage());
                }
            }
            else
            {
                ErrorText.Text = "Please enter both username and password.";
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
           
            if (this.NavigationService != null)
            {
                this.NavigationService.Navigate(new RegisterPage());
            }
        }
    }
}