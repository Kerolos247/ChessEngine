using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.AspNetCore.SignalR.Client;
using chess.Services;

namespace chess.ViewModels
{
    public partial class CreateRoomViewModel : ObservableObject
    {
        private const string BackendUrl = "http://localhost:5000/gameHub";

        private readonly Action<HubConnection?, string> _navigateToGame;
        private readonly Action _navigateToLogin;
        private readonly Action _navigateBack;
        private readonly Action<string, string> _showWarning;
        private readonly Action<string, string> _showError;
        private readonly Action<string> _copyToClipboard;
        private readonly Action<Action> _dispatch;
        private readonly Func<Func<Task>, Task> _dispatchAsync;

        private HubConnection? _hubConnection;

        [ObservableProperty]
        private string _roomCode = "------";

        [ObservableProperty]
        private string _copyButtonText = "Copy";

        public CreateRoomViewModel(
            Action<HubConnection?, string> navigateToGame,
            Action navigateToLogin,
            Action navigateBack,
            Action<string, string> showWarning,
            Action<string, string> showError,
            Action<string> copyToClipboard,
            Action<Action> dispatch,
            Func<Func<Task>, Task> dispatchAsync)
        {
            _navigateToGame = navigateToGame;
            _navigateToLogin = navigateToLogin;
            _navigateBack = navigateBack;
            _showWarning = showWarning;
            _showError = showError;
            _copyToClipboard = copyToClipboard;
            _dispatch = dispatch;
            _dispatchAsync = dispatchAsync;
        }

        public async Task InitializeRoomAsync()
        {
            try
            {
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(BackendUrl, options =>
                    {
                        options.AccessTokenProvider = () => Task.FromResult(BackendService.Instance.JwtToken);
                    })
                    .WithAutomaticReconnect()
                    .Build();

                _hubConnection.On<string>("ForceLogout", async (message) =>
                {
                    await _dispatchAsync(async () =>
                    {
                        _showWarning(message, "Force Logout");
                        BackendService.Instance.ClearSession();
                        if (_hubConnection != null)
                        {
                            await _hubConnection.StopAsync();
                            await _hubConnection.DisposeAsync();
                            _hubConnection = null;
                        }
                        _navigateToLogin();
                    });
                });

                _hubConnection.On("GameStarted", () =>
                {
                    _dispatch(() =>
                    {
                        _navigateToGame(_hubConnection, RoomCode);
                    });
                });

                await _hubConnection.StartAsync();

                RoomCode = await _hubConnection.InvokeAsync<string>("CreateRoom");
            }
            catch (Exception ex)
            {
                _showError($"Connection error: {ex.Message}", "Error");
            }
        }

        [RelayCommand]
        private void CopyCode()
        {
            if (!string.IsNullOrEmpty(RoomCode) && RoomCode != "------")
            {
                _copyToClipboard(RoomCode);
                CopyButtonText = "Copied! ✓";
            }
        }

        [RelayCommand]
        private async Task BackAsync()
        {
            if (_hubConnection != null)
            {
                await _hubConnection.StopAsync();
                await _hubConnection.DisposeAsync();
                _hubConnection = null;
            }

            _navigateBack();
        }
    }
}
