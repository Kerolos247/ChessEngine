using System.Windows;
using chess.Enum;
using chess.UI.Controls;

namespace chess
{
    public partial class ChooseAiOrFreind : Window
    {
        int selectMinutes;
        int boardid;
        public ChooseAiOrFreind(int selectMinutes,int boardid)
        {
            InitializeComponent();
            this.selectMinutes = selectMinutes;
            this.boardid = boardid;
        }

        // عند اختيار اللعب ضد الكمبيوتر
        private void BtnVsAi_Click(object sender, RoutedEventArgs e)
        {
            ChooseAILevel levelWindow = new ChooseAILevel(selectMinutes,boardid);

            // إذا اختار المستوى بنجاح
            if (levelWindow.ShowDialog() == true)
            {
                AILevel selectedLevel = levelWindow.SelectedLevel;

                // هنا تبدأ اللعبة مع تمرير المستوى المختار
                //StartGame(isVsAi: true, level: selectedLevel);
                MainWindow mainWindow = new MainWindow(selectMinutes, boardid, selectedLevel);
                mainWindow.Show();
                this.Hide();
                this.Close(); // إغلاق صفحة الاختيار
            }
        }

        // عند اختيار اللعب ضد صديق
        private void BtnVsFriend_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow(selectMinutes, boardid);
            mainWindow.Show();
            this.Hide();
            this.Close(); // إغلاق صفحة الاختيار
        }

       
    }
}