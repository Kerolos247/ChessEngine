using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.AspNetCore.SignalR.Client;
using chess.Services;

namespace chess.ViewModels
{
    public partial class JoinRoomViewModel : ObservableObject
    {
        private const string BackendUrl = "http://localhost:5000/gameHub";

        private readonly Action<HubConnection?, string> _navigateToGame;
        private readonly Action _navigateToLogin;
        private readonly Action _navigateBack;
        private readonly Action<string, string> _showWarning;
        private readonly Action<Action> _dispatch;
        private readonly Func<Func<Task>, Task> _dispatchAsync;

        private HubConnection? _hubConnection;

        [ObservableProperty]
        private string _roomCode = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _isErrorVisible;

        [ObservableProperty]
        private string _joinButtonText = "Join Match";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(JoinGameCommand))]
        private bool _isJoinEnabled = true;

        public JoinRoomViewModel(
            Action<HubConnection?, string> navigateToGame,
            Action navigateToLogin,
            Action navigateBack,
            Action<string, string> showWarning,
            Action<Action> dispatch,
            Func<Func<Task>, Task> dispatchAsync)
        {
            _navigateToGame = navigateToGame;
            _navigateToLogin = navigateToLogin;
            _navigateBack = navigateBack;
            _showWarning = showWarning;
            _dispatch = dispatch;
            _dispatchAsync = dispatchAsync;
        }

        partial void OnRoomCodeChanged(string value)
        {
            if (IsErrorVisible)
            {
                IsErrorVisible = false;
            }
        }

        [RelayCommand(CanExecute = nameof(IsJoinEnabled))]
        private async Task JoinGameAsync()
        {
            string code = RoomCode.Trim();

            if (string.IsNullOrEmpty(code) || code.Length < 6)
            {
                ShowError("Please enter a valid 6-character room code.");
                return;
            }

            try
            {
                IsJoinEnabled = false;
                JoinButtonText = "Connecting...";
                IsErrorVisible = false;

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
                        _navigateToGame(_hubConnection, code);
                    });
                });

                await _hubConnection.StartAsync();

                JoinButtonText = "Waiting 5 seconds to sync test...";
                await Task.Delay(5000);

                bool success = await _hubConnection.InvokeAsync<bool>("JoinRoom", code);

                if (!success)
                {
                    ShowError("Room not found or already full!");
                    ResetButton();

                    await _hubConnection.StopAsync();
                    await _hubConnection.DisposeAsync();
                    _hubConnection = null;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Connection failed: {ex.Message}");
                ResetButton();

                if (_hubConnection != null)
                {
                    await _hubConnection.DisposeAsync();
                    _hubConnection = null;
                }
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

        private void ShowError(string message)
        {
            ErrorMessage = message;
            IsErrorVisible = true;
        }

        private void ResetButton()
        {
            IsJoinEnabled = true;
            JoinButtonText = "Join Match";
        }
    }
}
