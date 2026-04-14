//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Data;
//using System.Windows.Documents;
//using System.Windows.Input;
//using System.Windows.Media;
//using System.Windows.Media.Imaging;
//using System.Windows.Shapes;
//using chess.Enum;

//namespace chess
//{
//    /// <summary>
//    /// Interaction logic for StartWindow.xaml
//    /// </summary>
//    public partial class StartWindow : Window
//    {
//        public StartWindow()
//        {
//            InitializeComponent();
//        }
//        private void TimeBtn_Click(object sender, RoutedEventArgs e)
//        {
//            // 1. الوقت
//            int selectedMinutes = int.Parse(((Button)sender).Tag.ToString());

//            // 2. اختيار اللوحة
//            BoardPickerWindow boardPicker = new BoardPickerWindow(selectedMinutes);
//            this.Hide(); // إخفاء النافذة الحالية أثناء اختيار اللوحة

//            if (boardPicker.ShowDialog() != true)
//                return;

//            int boardId = boardPicker.SelectedBoardNumber;

//            // 3. اختيار مستوى الـ AI
//            ChooseAILevel aiPicker = new ChooseAILevel(selectedMinutes, boardId);

//            if (aiPicker.ShowDialog() != true)
//                return;

//            AILevel level = aiPicker.SelectedLevel;

//            // 4. تشغيل اللعبة
//            MainWindow gameWindow = new MainWindow(selectedMinutes, boardId, level);
//            gameWindow.Show();

//            // 5. إغلاق النافذة الحالية
//            this.Close();
//        }
//    }
// }
using System.Windows;

namespace chess
{
    public partial class StartWindow : Window
    {
        public StartWindow()
        {
            InitializeComponent();
           
        }

        private void Play_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PlayPage());
           
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            //MainFrame.Navigate(new ProfilePage());
        }

        private void Puzzles_Click(object sender, RoutedEventArgs e)
        {
            //MainFrame.Navigate(new PuzzlesPage());
        }
    }
}

