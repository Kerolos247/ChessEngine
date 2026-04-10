using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace chess
{
    public partial class BoardPickerWindow : Window
    {
        // الرقم المختار من اللوحة
        public int SelectedBoardNumber { get; private set; } = 0;

        private int selectMinutes;

        // مسارات الصور
        private readonly string[] imagePaths = new string[]
        {
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201605.png",
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201646.png",
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201836.png",
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201924.png"
        };

        public BoardPickerWindow(int selectMinut)
        {
            InitializeComponent();

            this.selectMinutes = selectMinut;

            LoadImagesToUI();
        }

        // تحميل الصور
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
                MessageBox.Show("Error loading images:\n" + ex.Message);
            }
        }

        // اختيار اللوحة
        private void SelectBoard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var selectedBorder = sender as Border;

            if (selectedBorder == null) return;

            // reset borders
            Border1.BorderBrush =
            Border2.BorderBrush =
            Border3.BorderBrush =
            Border4.BorderBrush = Brushes.Transparent;

            // highlight selected
            selectedBorder.BorderBrush = Brushes.Gold;

            // get index
            int index = int.Parse(selectedBorder.Tag.ToString());

            SelectedBoardNumber = index + 1;
        }

        // تأكيد الاختيار
        private void FinalConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedBoardNumber == 0)
            {
                MessageBox.Show("من فضلك اختر لوحة أولاً!");
                return;
            }

            // مهم: نقفل النافذة ونرجع value
            ChooseAiOrFreind aiOrFriendWindow = new ChooseAiOrFreind(selectMinutes, SelectedBoardNumber);
            aiOrFriendWindow.Show();
            this.Close();
        }
    }
}