using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Media;
using chess.Enum;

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

            // اختيار مستوى افتراضي أو تعطيل زر Next حتى يتم الاختيار
            // NextBtn.IsEnabled = false; 
        }

        private void LevelButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                string tagValue = btn.Tag.ToString();

                try
                {
                    // 2. استخدام System.Enum لتجنب التعارض مع اسم الفولدر بتاعك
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

            // الانتقال للخطوة التالية (مثلاً فتح نافذة اللعبة)
            MainWindow gameWindow = new MainWindow(_minutes, _board,selectedDifficulty);
            gameWindow.Show();

            // إغلاق النافذة الحالية
            Window.GetWindow(this)?.Close();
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