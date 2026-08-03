using chess.Enum;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace chess.UI.Pages
{
    /// <summary>
    /// Interaction logic for CreateRoomPage.xaml
    /// </summary>
    public partial class CreateRoomPage : Page
    {
        private string _generatedCode = string.Empty;
        private HubConnection? _hubConnection;

        // غير الـ URL حسب المنفذ (Port) الشغال عندك في الـ Backend
        private const string BackendUrl = "http://localhost:5000/gameHub";

        public CreateRoomPage()
        {
            InitializeComponent();
            InitRoomAsync();
        }

        private async void InitRoomAsync()
        {
            try
            {
                // 1. إعداد وتشكيل الاتصال مع SignalR Hub
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(BackendUrl)
                    .WithAutomaticReconnect()
                    .Build();

                // 2. الاستماع لحدث بدء اللعبة من السيرفر (لما اللاعب الثاني يعمل Join)
                _hubConnection.On("GameStarted", () =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        // الانتقال فوراً لصفحة MainPage وتمرير جميع القيم المطلوبة للـ Host (اللون الأبيض)
                        NavigationService?.Navigate(new MainPage(
                            Minutes: 10,
                            boardNumber: 1,
                            isOnlineGame: true, // 👈 هنا التعديل: i صغيرة بدل I كبيرة
                            Ailevel: AILevel.None,
                            hubConnection: _hubConnection,
                            roomCode: _generatedCode,
                            myColor: "White"
                        ));
                    });
                });

                // 3. بدء الاتصال بالسيرفر
                await _hubConnection.StartAsync();

                // 4. استدعاء الميثود CreateRoom في الـ Hub للحصول على كود الغرفة
                _generatedCode = await _hubConnection.InvokeAsync<string>("CreateRoom");

                // 5. عرض الكود في الشاشة
                TxtRoomCode.Text = _generatedCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CopyCode_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_generatedCode))
            {
                Clipboard.SetText(_generatedCode);
                TxtCopyBtn.Text = "Copied! ✓";
            }
        }

        private async void Back_Click(object sender, RoutedEventArgs e)
        {
            // غلق الاتصال بالسيرفر عند إلغاء الغرفة والرجوع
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