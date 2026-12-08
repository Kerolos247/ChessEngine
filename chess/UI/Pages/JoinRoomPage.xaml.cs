using chess.Enum;
using chess.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace chess.UI.Pages
{
    public partial class JoinRoomPage : Page
    {
        public JoinRoomPage()
        {
            InitializeComponent();
            DataContext = new JoinRoomViewModel(
                navigateToGame: (hubConnection, roomCode) =>
                {
                    int gameMinutes = 10;
                    int boardNumber = 1;
                    bool isOnline = true;

                    NavigationService?.Navigate(new MainPage(
                        Minutes: gameMinutes,
                        boardNumber: boardNumber,
                        isOnlineGame: isOnline,
                        Ailevel: AILevel.None,
                        hubConnection: hubConnection,
                        roomCode: roomCode,
                        myColor: "Black"
                    ));
                },
                navigateToLogin: () =>
                {
                    NavigationService?.Navigate(new LoginPage());
                },
                navigateBack: () =>
                {
                    if (NavigationService?.CanGoBack == true)
                    {
                        NavigationService.GoBack();
                    }
                },
                showWarning: (message, title) =>
                {
                    MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
                },
                dispatch: action =>
                {
                    Dispatcher.Invoke(action);
                },
                dispatchAsync: async func =>
                {
                    await Dispatcher.InvokeAsync(func).Task.Unwrap();
                });
        }

        private void TxtRoomCode_GotFocus(object sender, RoutedEventArgs e)
        {
            TxtRoomCode.SelectAll();
        }
    }
}
