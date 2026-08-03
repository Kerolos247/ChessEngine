using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Media;
using chess.Enum;
using chess.Models;

namespace chess
{
    public partial class ChooseLevelAiPage : Page
    {
        private string selectedLevel = "";
        private int _minutes;
        private int _board;
        private AILevel selectedDifficulty=AILevel.None;

        public ChooseLevelAiPage(int minutes, int board)
        {
            InitializeComponent();
            _minutes = minutes;
            _board = board;

          
            // NextBtn.IsEnabled = false; 
        }

        private void LevelButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                string tagValue = btn.Tag.ToString();

                try
                {
                   
                    selectedDifficulty = (AILevel)System.Enum.Parse(typeof(AILevel), tagValue, true);
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

                ResetButtonEffects();
                btn.Opacity = 0.5;
            }
        }

        private void NextBtn_Click(object sender, RoutedEventArgs e)
        {
            if (selectedDifficulty== AILevel.None)
            {
                MessageBox.Show("" + selectedDifficulty);
                return;
            }
            this.NavigationService.Navigate(new MainPage(_minutes, _board, false, selectedDifficulty));
        }

        private void ResetButtonEffects()
        {
           
            foreach (var child in LevelsStack.Children)
            {
               
                if (child is Button btn)
                {
                    btn.Opacity = 1.0;
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }
    }
}