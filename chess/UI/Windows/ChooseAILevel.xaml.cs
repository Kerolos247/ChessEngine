using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using chess.Enum;

namespace chess
{
    /// <summary>
    /// Interaction logic for ChooseAILevel.xaml
    /// </summary>
    public partial class ChooseAILevel : Window
    {
        // خاصية لحفظ المستوى المختار للوصول إليه من النافذة الرئيسية
        public AILevel SelectedLevel { get; private set; }
        private int selectedMinutes;
        private int boardid;

        public ChooseAILevel(int selectMinutes,int boardid)
        {
            InitializeComponent();
            this.selectedMinutes = selectMinutes;
            this.boardid = boardid;
        }

        private void LevelButton_Click(object sender, RoutedEventArgs e)
        {
            // استخراج القيمة من الـ Tag الخاص بالزر
            var button = sender as Button;
            string levelTag = button?.Tag.ToString();

            switch (levelTag)
            {
                case "Beginner":
                    SelectedLevel = AILevel.Beginner;
                    break;
                case "Intermediate":
                    SelectedLevel = AILevel.Intermediate;
                    break;
                case "CandidateMaster":
                    SelectedLevel = AILevel.CandidateMaster;
                    break;
                case "Grandmaster":
                    SelectedLevel = AILevel.Grandmaster;
                    break;
            }

            // إغلاق النافذة بعد الاختيار
            
            MainWindow gameWindow = new MainWindow(selectedMinutes, boardid, SelectedLevel);
            gameWindow.Show();
            this.Close();
        }
    }
}
