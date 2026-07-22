using System.Windows;

namespace MiniD1.WPF.TestHost
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        [STAThread]
        public static void Main(string[] args)
        {
            var app = new App();
            app.InitializeComponent();

            // No window name supplied
            if (args.Length == 0)
            {
                MessageBox.Show("No window specified.");
                return;
            }

            string windowName = args[0];

            // Look up the window type
            if (!WindowHelper.Windows.TryGetValue(windowName, out Type? windowType))
            {
                MessageBox.Show($"Unknown window: {windowName}");
                return;
            }

            // Create the window
            Window window = (Window)Activator.CreateInstance(windowType)!;

            // Run it
            app.Run(window);
        }
    }

}
