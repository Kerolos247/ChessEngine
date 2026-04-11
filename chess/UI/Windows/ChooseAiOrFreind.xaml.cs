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

       
        private void BtnVsAi_Click(object sender, RoutedEventArgs e)
        {
            ChooseAILevel levelWindow = new ChooseAILevel(selectMinutes,boardid);

           
            if (levelWindow.ShowDialog() == true)
            {
                AILevel selectedLevel = levelWindow.SelectedLevel;

               
                MainWindow mainWindow = new MainWindow(selectMinutes, boardid, selectedLevel);
                mainWindow.Show();
                this.Hide();
                this.Close(); 
            }
        }

        
        private void BtnVsFriend_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow(selectMinutes, boardid);
            mainWindow.Show();
            this.Hide();
            this.Close();
        }

       
    }
}