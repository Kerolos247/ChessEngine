using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using chess.Models;
using chess.UI.Pages;

namespace chess
{
    public partial class SelectBoardPage : Page
    {
        public int SelectedBoardNumber { get; private set; } = -1;
        bool IsAi=false;
        bool IsOnlineGame=false;
        bool IsCoach=false;
        bool Isfreind = false;

        private readonly string[] imagePaths = new string[]
        {
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-06-17 110911.png",
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-06-17 110411.png",
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-06-17 110809.png",
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-06-17 110840.png",
        };

        public SelectBoardPage(int minutes,bool IsAi,bool IsOnlineGame,bool IsCoach,bool Isfreind)
        {
            InitializeComponent();
            LoadImagesToUI();
            this.IsAi = IsAi;
            this.IsOnlineGame = IsOnlineGame;
            this.IsCoach = IsCoach;
            this.Isfreind = Isfreind;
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
            GameSettingsPlayOffline.SelectedBoard = SelectedBoardNumber;
           

            if (IsOnlineGame)
            {
                NavigationService.Navigate(new CreateRoomPage());
                return;
            }

          
            if (IsCoach)
            {
              
               

                NavigationService.Navigate(new MainPage(
                    GameSettingsPlayOffline.SelectedTime,
                    GameSettingsPlayOffline.SelectedBoard,
                    isOnlineGame: false,
                    isCoach: true
                ));
                return;
            }

           
            if (IsAi)
            {
                NavigationService.Navigate(new ChooseLevelAiPage(
                    GameSettingsPlayOffline.SelectedTime,
                    GameSettingsPlayOffline.SelectedBoard
                ));
                return;
            }

           
            NavigationService.Navigate(new MainPage(
                GameSettingsPlayOffline.SelectedTime,
                GameSettingsPlayOffline.SelectedBoard,
                isOnlineGame: false, isFreind: true
            ));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}