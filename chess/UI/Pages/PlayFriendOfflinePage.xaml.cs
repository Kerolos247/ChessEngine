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

        
        private int selectedTime = 10;
        bool IsAi = false;
        bool IsOnlineGmae = false;
        bool IsCoach = false;
        bool Isfreind = false;

        public PlayFriendOfflinePage(bool IsAi, bool IsOnlineGame,bool IsCoach,bool Isfreind)
        {
            InitializeComponent();
            this.IsAi = IsAi;
            this.IsOnlineGmae = IsOnlineGame;
            this.IsCoach = IsCoach;
            this.Isfreind = Isfreind;
        }

      
        private void TimeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                
                GameSettingsPlayOffline.SelectedTime = int.Parse(btn.Tag.ToString());

                
                ResetTimeButtonEffects();

              
                btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0B115"));
                btn.Foreground = Brushes.Black;
            }
        }

        private void ResetTimeButtonEffects()
        {
           
            foreach (var child in TimeOptionsStack.Children)
            {
               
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
               
                else if (child is Button singleBtn && singleBtn.Tag != null)
                {
                    singleBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#262421"));
                    singleBtn.Foreground = Brushes.White;
                }
            }
        }
        
        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

       
        private void NextBtn_Click(object sender, RoutedEventArgs e)
        {
            
            this.NavigationService.Navigate(new SelectBoardPage(selectedTime,IsAi,IsOnlineGmae,IsCoach,Isfreind));
        }
    }
}