using System.Windows.Controls;
using chess.UI.Pages;
using chess.ViewModels;

namespace chess
{
    public partial class PlayPage : Page
    {
        public PlayPage()
        {
            InitializeComponent();
            DataContext = new PlayViewModel(
                navigateToPlayBot: () =>
                {
                    PlayFrame.Navigate(new PlayFriendOfflinePage(true, false, false, false));
                },
                navigateToPlayFriend: () =>
                {
                    PlayFrame.Navigate(new PlayFriendOfflinePage(false, false, false, true));
                },
                navigateToPlayCoach: () =>
                {
                    PlayFrame.Navigate(new PlayFriendOfflinePage(false, false, true, false));
                },
                navigateToPlayOnline: () =>
                {
                    PlayFrame.Navigate(new OnlineLobbyPage());
                });
        }
    }
}
