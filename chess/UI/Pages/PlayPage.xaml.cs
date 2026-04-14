using System.Windows;
using System.Windows.Controls;

namespace chess
{
    public partial class PlayPage : Page
    {
        public PlayPage()
        {
            InitializeComponent();
        }

        private void PlayBot_Click(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            PlayFrame.Navigate(new PlayFriendOfflinePage(true));
        }

        private void PlayFriend_Click(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            PlayFrame.Navigate(new PlayFriendOfflinePage(false)); // الانتقال لصفحة الصديق
        }

        private void PlayCoach_Click(object sender, RoutedEventArgs e)
        {
            //MainMenu.Visibility = Visibility.Collapsed;
            //PlayFrame.Navigate(new PlayCoachPage());    // الانتقال لصفحة المدرب
        }
    }
}