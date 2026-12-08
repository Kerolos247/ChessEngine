using chess.Enum;
using chess.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace chess.UI.Pages
{
    public partial class CreateRoomPage : Page
    {
        private readonly CreateRoomViewModel _viewModel;
        private bool _isInitialized;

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
        }

        private async void CreateRoomPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isInitialized)
            {
                return;
            }

            _isInitialized = true;
            await _viewModel.InitializeRoomAsync();
        }
    }
}
