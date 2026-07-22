using System.Windows;

namespace MiniD1.WPF.TestHost.Button
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class SimpleButtonWindow : Window
    {
        public bool WasClicked { get; private set; }

        public SimpleButtonWindow()
        {
            InitializeComponent();
        }

        private void BtnClick_Click(object sender, RoutedEventArgs e)
        {
            WasClicked = true;
            Title = "Clicked";
        }
    }
}
