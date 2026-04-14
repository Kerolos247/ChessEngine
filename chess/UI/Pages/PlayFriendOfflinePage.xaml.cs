using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Navigation;
using chess.Models;

namespace chess
{
    public partial class PlayFriendOfflinePage : Page
    {
        // متغير لحفظ الوقت المختار (الافتراضي 10 دقائق)
        private int selectedTime = 10;
        bool IsAi = false;

        public PlayFriendOfflinePage(bool IsAi)
        {
            InitializeComponent();
            this.IsAi = IsAi;
        }

        // عند الضغط على أي زر وقت
        private void TimeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                // 1. حفظ الوقت في الإعدادات
                GameSettingsPlayOffline.SelectedTime = int.Parse(btn.Tag.ToString());

                // 2. ريست لكل الأزرار عشان نشيل اللون من القديم
                ResetTimeButtonEffects();

                // 3. تلوين الزرار المختار حالياً
                // هنغير الخلفية للون ذهبي مثلاً ونخلي الكلام أسود عشان يوضح
                btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0B115"));
                btn.Foreground = Brushes.Black;
            }
        }

        private void ResetTimeButtonEffects()
        {
            // بنلف على كل الأزرار داخل الـ StackPanel ونرجع لونها الأصلي
            foreach (var child in TimeOptionsStack.Children)
            {
                // لو الأزرار جوه UniformGrid، لازم نلف جواها هي كمان
                if (child is UniformGrid grid)
                {
                    foreach (var gridChild in grid.Children)
                    {
                        if (gridChild is Button timeBtn)
                        {
                            timeBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#262421"));
                            timeBtn.Foreground = Brushes.White;
                        }
                    }
                }
                // لو فيه أزرار برا الـ UniformGrid (زي زرار Back)
                else if (child is Button singleBtn && singleBtn.Tag != null)
                {
                    singleBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#262421"));
                    singleBtn.Foreground = Brushes.White;
                }
            }
        }
        // زر الرجوع
        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        // زر الانتقال لصفحة اختيار اللوحة
        private void NextBtn_Click(object sender, RoutedEventArgs e)
        {
            // ننتقل لصفحة SelectBoardPage ونمرر لها الوقت المختار
            this.NavigationService.Navigate(new SelectBoardPage(selectedTime,IsAi));
        }
    }
}