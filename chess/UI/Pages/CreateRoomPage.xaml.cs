using chess.Enum;
using chess.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace chess.UI.Pages
{
    public partial class CreateRoomPage : Page
    {
        private readonly CreateRoomViewModel _viewModel;

        public CreateRoomPage()
        {
            InitializeComponent();
            _viewModel = new CreateRoomViewModel(
                navigateToGame: (hubConnection, roomCode) =>
                {
                    NavigationService?.Navigate(new MainPage(
                        Minutes: 10,
                        boardNumber: 1,
                        isOnlineGame: true,
                        Ailevel: AILevel.None,
                        hubConnection: hubConnection,
                        roomCode: roomCode,
                        myColor: "White"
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
                showError: (message, title) =>
                {
                    MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
                },
                copyToClipboard: code =>
                {
                    Clipboard.SetText(code);
                },
                dispatch: action =>
                {
                    Dispatcher.Invoke(action);
                },
                dispatchAsync: async func =>
                {
                    await Dispatcher.InvokeAsync(func).Task.Unwrap();
                });

            DataContext = _viewModel;
            Loaded += CreateRoomPage_Loaded;
            Unloaded += CreateRoomPage_Unloaded;
        }

        private async void CreateRoomPage_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= CreateRoomPage_Loaded;
            await _viewModel.InitializeRoomAsync();
        }

        private async void CreateRoomPage_Unloaded(object sender, RoutedEventArgs e)
        {
            await _viewModel.CleanupOnUnloadAsync();
        }
    }
}
