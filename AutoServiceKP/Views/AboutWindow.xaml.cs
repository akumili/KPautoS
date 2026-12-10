using System.Windows;

namespace AutoServiceKP.Views
{
    /// <summary>
    /// логика взаимодействия
    /// </summary>
    public partial class AboutWindow : Window
    {
     
        public AboutWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// закрывает текущее окно.
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}