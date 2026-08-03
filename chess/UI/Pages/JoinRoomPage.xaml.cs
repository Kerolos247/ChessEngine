using chess.Enum;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace chess.UI.Pages
{
    public partial class JoinRoomPage : Page
    {
        private HubConnection? _hubConnection;

        // نفس رابط السيرفر المعتمد في CreateRoomPage (تأكد من Port الـ API عندك)
        private const string BackendUrl = "http://localhost:5000/gameHub";

        public JoinRoomPage()
        {
            InitializeComponent();
        }

        private async void JoinGame_Click(object sender, RoutedEventArgs e)
        {
            string code = TxtRoomCode.Text.Trim();

            if (string.IsNullOrEmpty(code) || code.Length < 6)
            {
                ShowError("Please enter a valid 6-character room code.");
                return;
            }

            try
            {
                // UI Loading state
                BtnJoin.IsEnabled = false;
                TxtBtnStatus.Text = "Connecting...";
                TxtError.Visibility = Visibility.Collapsed;

                // 1. بناء الاتصال بالـ SignalR Hub
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(BackendUrl)
                    .WithAutomaticReconnect()
                    .Build();

                // 2. الاستماع لحدث بدء المباراة (أول ما JoinRoom ينجح والسيرفر يبعت GameStarted)
                _hubConnection.On("GameStarted", () =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        // 1. تحديد خيارات المباراة
                        int gameMinutes = 10;
                        int boardNumber = 1;
                        bool isOnline = true;

                        // 2. الانتقال لصفحة MainPage وتمرير كل الـ Parameters المطلوبة للاعب الثاني (الأسود)
                        NavigationService?.Navigate(new MainPage(
                            Minutes: gameMinutes,
                            boardNumber: boardNumber,
                            isOnlineGame: isOnline, // 👈 التعديل هنا: i صغيرة بدلاً من I كبيرة
                            Ailevel: AILevel.None,
                            hubConnection: _hubConnection,
                            roomCode: code,
                            myColor: "Black"
                        ));
                    });
                });

                // 3. بدء الاتصال بالسيرفر
                await _hubConnection.StartAsync();

                // 4. استدعاء الميثود JoinRoom في الـ Hub وتمرير الكود
                bool success = await _hubConnection.InvokeAsync<bool>("JoinRoom", code);

                if (!success)
                {
                    ShowError("Room not found or already full!");
                    ResetButton();

                    // قطع الاتصال لو الغرفة مش موجودة
                    await _hubConnection.StopAsync();
                    await _hubConnection.DisposeAsync();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Connection failed: {ex.Message}");
                ResetButton();

                if (_hubConnection != null)
                {
                    await _hubConnection.DisposeAsync();
                }
            }
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }

        private void ResetButton()
        {
            BtnJoin.IsEnabled = true;
            TxtBtnStatus.Text = "Join Match";
        }

        private void TxtRoomCode_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtError.Visibility == Visibility.Visible)
            {
                TxtError.Visibility = Visibility.Collapsed;
            }
        }

        private void TxtRoomCode_GotFocus(object sender, RoutedEventArgs e)
        {
            TxtRoomCode.SelectAll();
        }

        private async void Back_Click(object sender, RoutedEventArgs e)
        {
            // غلق الاتصال عند الخروج لو كان مفتوحاً
            if (_hubConnection != null)
            {
                await _hubConnection.StopAsync();
                await _hubConnection.DisposeAsync();
            }

            if (NavigationService?.CanGoBack == true)
            {
                NavigationService.GoBack();
            }
        }
    }
}