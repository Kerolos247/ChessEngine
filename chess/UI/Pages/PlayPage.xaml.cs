using System.Windows;
using System.Windows.Controls;
using chess.UI.Pages;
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
            PlayFrame.Navigate(new PlayFriendOfflinePage(true,false,false,false));
        }

        private void PlayFriend_Click(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            PlayFrame.Navigate(new PlayFriendOfflinePage(false,false,false,true));
        }

        private void PlayCoach_Click(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            PlayFrame.Navigate(new PlayFriendOfflinePage(false, false, true,false));
        }
        private void PlayOnline_Click(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            PlayFrame.Navigate(new OnlineLobbyPage());
        }
    }
}