using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using ChessDotNet;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.AspNetCore.SignalR.Client;
using chess.Core;
using chess.Enum;
using chess.Models;
using chess.Services;
using System.Windows;

namespace chess.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly TimeManagement _timeManagement;
        private HubConnection? _hubConnection;
        private readonly Action<Action> _dispatch;
        private readonly Action<string, string> _applyNetworkMove;
        private readonly Action _executeUndo;
        private readonly Action _executeRedo;
        private readonly Func<Task> _requestAiHintAsync;
        private readonly Func<bool> _canUndo;
        private readonly Action _stopTimers;
        private readonly Action _stopClock;
        private readonly Action _navigateToStart;
        private readonly Func<string, string, bool> _confirmQuit;
        private readonly Action<string> _showInfo;
        private readonly Action<string, string> _showWarning;

        private bool _isMatchSavedToBackend = false;

        public bool IsOnlineGame { get; }
        public bool IsCoach { get; }
        public bool IsFriend { get; }
        public bool IsComputer { get; }
        public AILevel AiLevel { get; }
        public string? RoomCode { get; }
        public string MyColor { get; }
        public bool IsReceivingNetworkMove { get; private set; }

        [ObservableProperty]
        private string _topTimerText = "15:00";

        [ObservableProperty]
        private string _bottomTimerText = "15:00";

        [ObservableProperty]
        private bool _isEvalBarVisible;

        [ObservableProperty]
        private bool _isLiveMatchBadgeVisible;

        [ObservableProperty]
        private bool _isHintButtonVisible;

        [ObservableProperty]
        private bool _isGameStopped;

        public ObservableCollection<string> WhiteCapturedPieces { get; } = new ObservableCollection<string>();
        public ObservableCollection<string> BlackCapturedPieces { get; } = new ObservableCollection<string>();

        public MainViewModel(
            int minutes,
            bool isOnlineGame,
            AILevel aiLevel,
            HubConnection? hubConnection,
            string? roomCode,
            string myColor,
            bool isCoach,
            bool isFriend,
            Action<Action> dispatch,
            Action<string, string> applyNetworkMove,
            Action executeUndo,
            Action executeRedo,
            Func<Task> requestAiHintAsync,
            Func<bool> canUndo,
            Action stopTimers,
            Action stopClock,
            Action navigateToStart,
            Func<string, string, bool> confirmQuit,
            Action<string> showInfo,
            Action<string, string> showWarning)
        {
            IsOnlineGame = isOnlineGame;
            AiLevel = aiLevel;
            _hubConnection = hubConnection;
            RoomCode = roomCode;
            MyColor = myColor;
            IsCoach = isCoach;
            IsFriend = isFriend;
            IsComputer = isCoach || aiLevel != AILevel.None;

            _dispatch = dispatch;
            _applyNetworkMove = applyNetworkMove;
            _executeUndo = executeUndo;
            _executeRedo = executeRedo;
            _requestAiHintAsync = requestAiHintAsync;
            _canUndo = canUndo;
            _stopTimers = stopTimers;
            _stopClock = stopClock;
            _navigateToStart = navigateToStart;
            _confirmQuit = confirmQuit;
            _showInfo = showInfo;
            _showWarning = showWarning;

            _timeManagement = new TimeManagement(minutes);

            IsHintButtonVisible = isCoach;
            IsEvalBarVisible = !(isOnlineGame || isFriend);
            IsLiveMatchBadgeVisible = isOnlineGame;

            TopTimerText = FormatSeconds(_timeManagement.GetBlackTime());
            BottomTimerText = FormatSeconds(_timeManagement.GetWhiteTime());
        }

        public void SetupOnlineListeners()
        {
            if (!IsOnlineGame || _hubConnection == null)
            {
                return;
            }

            BackendService.Instance.RegisterForceLogoutHandler(_hubConnection);

            _hubConnection.On<ChessMoveDto>("ReceiveMove", (move) =>
            {
                _dispatch(() =>
                {
                    if (move == null)
                    {
                        return;
                    }

                    IsReceivingNetworkMove = true;

                    try
                    {
                        _applyNetworkMove(move.From, move.To);
                    }
                    finally
                    {
                        IsReceivingNetworkMove = false;
                    }
                });
            });

            _hubConnection.On("PlayerDisconnected", () =>
            {
                _dispatch(async () =>
                {
                    if (IsGameStopped)
                    {
                        return;
                    }

                    _stopTimers();
                    IsGameStopped = true;
                    SaveMatchToBackend("Win");
                    await CleanupOnlineConnectionAsync();
                    _showInfo("Opponent disconnected. You win!");
                    _navigateToStart();
                });
            });
        }

        public async Task CleanupOnlineConnectionAsync()
        {
            if (!IsOnlineGame || _hubConnection == null)
            {
                return;
            }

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

            if (BackendService.Instance.IsAuthenticated)
            {
                await BackendService.Instance.ConnectSessionHubAsync();
            }
        }

        public async Task SendMoveToOpponentAsync(string from, string to, string? promotion = null)
        {
            if (IsOnlineGame && _hubConnection != null && !string.IsNullOrEmpty(RoomCode))
            {
                try
                {
                    var moveDto = new ChessMoveDto(RoomCode, from, to, promotion);
                    await _hubConnection.InvokeAsync("SendMove", moveDto);
                    Debug.WriteLine($"[SIGNALR SENT] Room: {RoomCode} | From: {from} -> To: {to}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[SIGNALR ERROR] Failed to send move: {ex.Message}");
                }
            }
        }

        public void OnClockTick(Player currentPlayer)
        {
            if (currentPlayer == Player.White)
            {
                _timeManagement.DecreaseWhiteTime();
            }
            else
            {
                _timeManagement.DecreaseBlackTime();
            }

            BottomTimerText = _timeManagement.GetFormattedTimeWhite();
            TopTimerText = _timeManagement.GetFormattedTimeBlack();
        }

        public bool CheckAndHandleTimeOver()
        {
            if (!_timeManagement.IsTimeOver())
            {
                return false;
            }

            _stopTimers();
            IsGameStopped = true;

            Player? winner = _timeManagement.GetWinner();
            bool userPlayedBlack = IsOnlineGame && MyColor.Equals("Black", StringComparison.OrdinalIgnoreCase);
            string matchResult = (userPlayedBlack ? (winner == Player.Black) : (winner == Player.White)) ? "Win" : "Loss";
            SaveMatchToBackend(matchResult);

            if (winner == Player.Black)
            {
                _showInfo("Black wins on time!");
            }
            else
            {
                _showInfo("White wins on time!");
            }

            _navigateToStart();
            return true;
        }

        public void OnPieceCaptured(string piece)
        {
            if (ChessUtils.IsWhitePiece(piece))
            {
                WhiteCapturedPieces.Add(piece);
            }
            else
            {
                BlackCapturedPieces.Add(piece);
            }
        }

        public void OnCheckmate(Player checkmatedPlayer)
        {
            bool userPlayedBlack = IsOnlineGame && MyColor.Equals("Black", StringComparison.OrdinalIgnoreCase);

            string result;
            if (userPlayedBlack)
            {
                result = (checkmatedPlayer == Player.White) ? "Win" : "Loss";
            }
            else
            {
                result = (checkmatedPlayer == Player.Black) ? "Win" : "Loss";
            }

            SaveMatchToBackend(result);
        }

        public void OnDraw()
        {
            _stopClock();
            SaveMatchToBackend("Draw");
            _showInfo("The game is a draw!");
        }

        [RelayCommand]
        private void Undo()
        {
            if (IsGameStopped)
            {
                return;
            }

            _executeUndo();
        }

        [RelayCommand]
        private void Redo()
        {
            if (IsGameStopped)
            {
                return;
            }

            _executeRedo();
        }

        [RelayCommand]
        private async Task HintAiAsync()
        {
            await _requestAiHintAsync();
        }

        [RelayCommand]
        private async Task LeaveMatch()
        {
            if (_confirmQuit("Are you sure you want to quit the game?", "Exit Game"))
            {
                await CleanupOnlineConnectionAsync();
                if (!_isMatchSavedToBackend && _canUndo())
                {
                    SaveMatchToBackend("Loss");
                    
                }

                _navigateToStart();
            }
        }

        private string GetCurrentMatchModeName()
        {
            if (IsOnlineGame)
            {
                return "Online";
            }

            if (IsComputer)
            {
                return "VS_AI";
            }

            return "OfflineWithFriend";
        }

        private async void SaveMatchToBackend(string result)
        {
            if (_isMatchSavedToBackend)
            {
                return;
            }

            _isMatchSavedToBackend = true;
            string mode = GetCurrentMatchModeName();
            await BackendService.Instance.RecordMatchAsync(result, mode);
        }

        private static string FormatSeconds(int seconds)
        {
            return TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss");
        }
    }
}
