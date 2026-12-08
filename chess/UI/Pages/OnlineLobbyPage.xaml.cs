using System.Windows.Controls;
using chess.ViewModels;

namespace chess.UI.Pages
{
    public partial class OnlineLobbyPage : Page
    {
        public OnlineLobbyPage()
        {
            InitializeComponent();
            DataContext = new OnlineLobbyViewModel(
                navigateToCreateRoom: () =>
                {
                    this.NavigationService?.Navigate(new PlayFriendOfflinePage(false, true, false, false));
                },
                navigateToJoinRoom: () =>
                {
                    this.NavigationService?.Navigate(new JoinRoomPage());
                },
                navigateBack: () =>
                {
                    if (NavigationService?.CanGoBack == true)
                    {
                        NavigationService.GoBack();
                    }
                });
        }
    }
}
