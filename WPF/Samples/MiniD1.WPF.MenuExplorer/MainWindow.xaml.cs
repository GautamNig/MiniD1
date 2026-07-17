using MiniD1.WPF.Menu;
using System.Windows;

namespace MiniD1.WPF.MenuExplorer;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var file = new MiniMenuItem { Header = "File" };
        var open = new MiniMenuItem { Header = "Open" };
        var save = new MiniMenuItem { Header = "Save" };
        var exit = new MiniMenuItem { Header = "Exit" };

        file.AddChild(open);
        file.AddChild(save);
        file.AddChild(exit);

        file.Expand();
        open.Toggle();

        Title =
            $"Root={file.Header}, " +
            $"Children={file.ItemCount}, " +
            $"Level={open.Level}, " +
            $"Expanded={file.IsExpanded}";
    }
}