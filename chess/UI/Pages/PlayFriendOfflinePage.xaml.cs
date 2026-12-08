using System.Windows.Controls;
using chess.ViewModels;

namespace chess
{
    public partial class PlayFriendOfflinePage : Page
    {
        public PlayFriendOfflinePage(bool IsAi, bool IsOnlineGame, bool IsCoach, bool Isfreind)
        {
            InitializeComponent();
            DataContext = new PlayFriendOfflineViewModel(
                IsAi,
                IsOnlineGame,
                IsCoach,
                Isfreind,
                navigateToSelectBoard: (selectedTime, isAi, isOnlineGame, isCoach, isFriend) =>
                {
                    this.NavigationService?.Navigate(new SelectBoardPage(selectedTime, isAi, isOnlineGame, isCoach, isFriend));
                },
                navigateBack: () =>
                {
                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                });
        }
    }
}
