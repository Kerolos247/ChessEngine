using System.Windows;
using System.Windows.Controls;

namespace chess
{
    public partial class StartPage : Page
    {
        public StartPage()
        {
            InitializeComponent();
        }

        private void Play_Click(object sender, RoutedEventArgs e)
        {
          
            //ContentFrame.Navigate(new PlayPage());
            this.NavigationService.Navigate(new PlayPage());
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            // مثال: ContentFrame.Navigate(new ProfilePage());
        }

        private void Puzzles_Click(object sender, RoutedEventArgs e)
        {
            // مثال: ContentFrame.Navigate(new PuzzlesPage());
        }
    }
}