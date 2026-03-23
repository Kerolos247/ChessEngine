using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace chess
{
    public partial class BoardPickerWindow : Window
    {
        // هذه الخاصية هي التي ستقرأها من النافذة الأخرى (تعطي 1 أو 2 أو 3 أو 4)
        public int SelectedBoardNumber { get; private set; } = 0;

        // مسارات الصور التي زودتني بها
        private readonly string[] imagePaths = new string[]
        {
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201605.png", // رقم 1
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201646.png", // رقم 2
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201836.png", // رقم 3
            @"C:\Users\keroA\OneDrive\Pictures\Screenshots\Screenshot 2026-03-17 201924.png"  // رقم 4
        };

        public BoardPickerWindow()
        {
            InitializeComponent();
            LoadImagesToUI();
        }

        private void LoadImagesToUI()
        {
            try
            {
                // ربط كل Image Control بمسار الصورة الخاص به
                Img1.Source = new BitmapImage(new Uri(imagePaths[0]));
                Img2.Source = new BitmapImage(new Uri(imagePaths[1]));
                Img3.Source = new BitmapImage(new Uri(imagePaths[2]));
                Img4.Source = new BitmapImage(new Uri(imagePaths[3]));
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل الصور، تأكد من وجودها في المسارات الصحيحة.\n" + ex.Message);
            }
        }

        private void SelectBoard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var selectedBorder = sender as Border;

            // تنظيف كل البراويز (إخفاء التحديد)
            Border1.BorderBrush = Border2.BorderBrush = Border3.BorderBrush = Border4.BorderBrush = Brushes.Transparent;

            // تمييز البرواز المختار باللون الذهبي
            selectedBorder.BorderBrush = Brushes.Gold;

            // استخراج الرقم من الـ Tag
            int index = int.Parse(selectedBorder.Tag.ToString());
            SelectedBoardNumber = index + 1; // يحول 0 لـ 1، و 1 لـ 2 وهكذا
        }

        private void FinalConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedBoardNumber == 0)
            {
                MessageBox.Show("من فضلك اضغط على شكل اللوحة الذي تفضله أولاً!");
                return;
            }

            // إغلاق النافذة بنجاح
            this.DialogResult = true;
            this.Close();
        }
    }
}