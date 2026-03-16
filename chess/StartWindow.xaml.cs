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
            // بناخد الوقت من خاصية الـ Tag اللي كتبناها في الـ XAML
            int selectedMinutes = int.Parse(((Button)sender).Tag.ToString());

            // بنفتح الـ MainWindow ونبعت لها الوقت
            MainWindow gameWindow = new MainWindow(selectedMinutes);
            gameWindow.Show();

            // بنقفل نافذة الاختيار
            this.Close();
        }
    }
}
