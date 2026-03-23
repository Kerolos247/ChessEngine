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

namespace chess
{
    /// <summary>
    /// Interaction logic for StartWindow.xaml
    /// </summary>
    public partial class StartWindow : Window
    {
        public StartWindow()
        {
            InitializeComponent();
        }
        private void TimeBtn_Click(object sender, RoutedEventArgs e)
        {
            int selectedMinutes = int.Parse(((Button)sender).Tag.ToString());

            BoardPickerWindow picker = new BoardPickerWindow();

            if (picker.ShowDialog() == true)
            {
                // بناخد رقم اللوحة (1 أو 2 أو 3 أو 4)
                int boardId = picker.SelectedBoardNumber;

                // بنفتح الـ MainWindow ونبعت لها الوقت ورقم اللوحة
                MainWindow gameWindow = new MainWindow(selectedMinutes, boardId);
                gameWindow.Show();

                this.Close();
            }
        }
    }
}
