using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using chess.Models;

namespace chess
{
    public partial class SelectBoardPage : Page
    {
        public int SelectedBoardNumber { get; private set; } = -1;
        private int selectMinutes;
        bool IsAi=false;

        // مسارات الصور (تأكد من صحتها في جهازك)
        private readonly string[] imagePaths = new string[]
        {
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201924.png",
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201605.png",
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201646.png",
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201836.png",
        };

        public SelectBoardPage(int minutes,bool IsAi)
        {
            InitializeComponent();
            this.selectMinutes = minutes;
            LoadImagesToUI();
            this.IsAi = IsAi;
        }

        private void LoadImagesToUI()
        {
            try
            {
                Img1.Source = new BitmapImage(new Uri(imagePaths[0]));
                Img2.Source = new BitmapImage(new Uri(imagePaths[1]));
                Img3.Source = new BitmapImage(new Uri(imagePaths[2]));
                Img4.Source = new BitmapImage(new Uri(imagePaths[3]));
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("خطأ في تحميل الصور: " + ex.Message);
            }
        }

        private void SelectBoard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var selectedBorder = sender as Border;

            if (selectedBorder == null)
                return;

           
            
            Border1.BorderBrush = Border2.BorderBrush = Border3.BorderBrush = Border4.BorderBrush = Brushes.Transparent;

         
            selectedBorder.BorderBrush = Brushes.Gold;

            int index = int.Parse(selectedBorder.Tag.ToString());

            SelectedBoardNumber = index;
           
        }

        private void FinalConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedBoardNumber == -1)
            {
                MessageBox.Show("من فضلك اختر لوحة أولاً!");
                return;
            }
            if (!IsAi)
            {
                GameSettingsPlayOffline.SelectedBoard = SelectedBoardNumber;
                MainWindow gameWindow = new MainWindow(GameSettingsPlayOffline.SelectedTime, GameSettingsPlayOffline.SelectedBoard);

                gameWindow.Show();
                Window currentWindow = Window.GetWindow(this);
                if (currentWindow != null)
                {
                    currentWindow.Close();
                }
            }
            else
            {
                ChooseLevelAiPage chooseLevelPage = new ChooseLevelAiPage(GameSettingsPlayOffline.SelectedTime, GameSettingsPlayOffline.SelectedBoard);
                this.NavigationService.Navigate(chooseLevelPage);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}