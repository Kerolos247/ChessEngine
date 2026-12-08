using System.Windows;
using System.Windows.Controls;
using chess.UI.Pages;
using chess.ViewModels;

namespace chess
{
    public partial class SelectBoardPage : Page
    {
        private readonly SelectBoardViewModel _viewModel;

        public int SelectedBoardNumber => _viewModel.SelectedBoardNumber;

        public SelectBoardPage(int minutes, bool IsAi, bool IsOnlineGame, bool IsCoach, bool Isfreind)
        {
            InitializeComponent();
            _viewModel = new SelectBoardViewModel(
                IsAi,
                IsOnlineGame,
                IsCoach,
                Isfreind,
                navigateToCreateRoom: () =>
                {
                    NavigationService?.Navigate(new CreateRoomPage());
                },
                navigateToCoachGame: (selectedTime, selectedBoard) =>
                {
                    NavigationService?.Navigate(new MainPage(
                        selectedTime,
                        selectedBoard,
                        isOnlineGame: false,
                        isCoach: true
                    ));
                },
                navigateToChooseAiLevel: (selectedTime, selectedBoard) =>
                {
                    NavigationService?.Navigate(new ChooseLevelAiPage(
                        selectedTime,
                        selectedBoard
                    ));
                },
                navigateToFriendGame: (selectedTime, selectedBoard) =>
                {
                    NavigationService?.Navigate(new MainPage(
                        selectedTime,
                        selectedBoard,
                        isOnlineGame: false,
                        isFreind: true
                    ));
                },
                navigateBack: () =>
                {
                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                },
                showMessage: message =>
                {
                    MessageBox.Show(message);
                });
            DataContext = _viewModel;
        }
    }
}
