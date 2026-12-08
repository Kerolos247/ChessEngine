using System;
using System.Threading;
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

        private readonly SemaphoreSlim _initLock = new SemaphoreSlim(1, 1);
        private HubConnection? _hubConnection;
        private IDisposable? _forceLogoutSubscription;
        private IDisposable? _gameStartedSubscription;
        private bool _hasInitialized;
        private bool _isHandedOffToGame;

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
            await _initLock.WaitAsync();
            try
            {
                if (_hasInitialized)
                {
                    return;
                }

                _hasInitialized = true;
                _isHandedOffToGame = false;

                await DisposeCurrentConnectionAsync();
                await BackendService.Instance.DisconnectSessionHubAsync();

                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(BackendUrl, options =>
                    {
                        options.AccessTokenProvider = () => Task.FromResult(BackendService.Instance.JwtToken);
                    })
                    .WithAutomaticReconnect()
                    .Build();

                _forceLogoutSubscription = _hubConnection.On<string>("ForceLogout", async (message) =>
                {
                    await _dispatchAsync(async () =>
                    {
                        _showWarning(message, "Force Logout");
                        BackendService.Instance.ClearSession();
                        await DisposeCurrentConnectionAsync();
                        _navigateToLogin();
                    });
                });

                _gameStartedSubscription = _hubConnection.On("GameStarted", () =>
                {
                    _dispatch(() =>
                    {
                        _isHandedOffToGame = true;
                        DisposePageSubscriptions();
                        _navigateToGame(_hubConnection, RoomCode);
                    });
                });

                await _hubConnection.StartAsync();

                RoomCode = await _hubConnection.InvokeAsync<string>("CreateRoom");
            }
            catch (Exception ex)
            {
                await DisposeCurrentConnectionAsync();
                if (BackendService.Instance.IsAuthenticated)
                {
                    await BackendService.Instance.ConnectSessionHubAsync();
                }
                _showError($"Connection error: {ex.Message}", "Error");
            }
            finally
            {
                _initLock.Release();
            }
        }

        public async Task CleanupOnUnloadAsync()
        {
            if (_isHandedOffToGame)
            {
                return;
            }

            bool hadConnection = _hubConnection != null;
            await DisposeCurrentConnectionAsync();

            if (hadConnection && BackendService.Instance.IsAuthenticated)
            {
                await BackendService.Instance.ConnectSessionHubAsync();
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
            if (!_isHandedOffToGame)
            {
                await DisposeCurrentConnectionAsync();
                if (BackendService.Instance.IsAuthenticated)
                {
                    await BackendService.Instance.ConnectSessionHubAsync();
                }
            }

            _navigateBack();
        }

        private void DisposePageSubscriptions()
        {
            _forceLogoutSubscription?.Dispose();
            _forceLogoutSubscription = null;
            _gameStartedSubscription?.Dispose();
            _gameStartedSubscription = null;
        }

        private async Task DisposeCurrentConnectionAsync()
        {
            DisposePageSubscriptions();

            if (_hubConnection != null)
            {
                var connectionToClose = _hubConnection;
                _hubConnection = null;

                try
                {
                    await connectionToClose.StopAsync();
                    await connectionToClose.DisposeAsync();
                }
                catch
                {
                }
            }
        }
    }
}
