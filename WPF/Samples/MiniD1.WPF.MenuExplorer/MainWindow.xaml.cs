using MiniD1.WPF.Menu;
using System.Diagnostics;
using System.Windows;
using System.Windows.Automation.Peers;

namespace MiniD1.WPF.MenuExplorer;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        AutomationPeer peer =
                UIElementAutomationPeer.CreatePeerForElement(MyButton);

        Debug.WriteLine(peer.GetClassName());
        Debug.WriteLine(peer.GetName());
        Debug.WriteLine(peer.GetAutomationControlType());

        //List.AddItem("Apple");
        //List.AddItem("Orange");
        //List.AddItem("Banana");
        FileMenu.Header = "File";
        FileMenu.AddChild(new MiniMenuItem { Header = "Open" });
        FileMenu.AddChild(new MiniMenuItem { Header = "Save" });
        FileMenu.AddChild(new MiniMenuItem { Header = "Exit" });

        UpdateStatus();

        Loaded += (_, _) =>
        {
            var container = FileMenu.ItemContainerGenerator.ContainerFromIndex(0);

            Debug.WriteLine(
                $"ReferenceEquals = {ReferenceEquals(container, FileMenu.Items[0])}");

            Debug.WriteLine(
                $"Container Type = {container?.GetType().Name}");

            Debug.WriteLine(
                $"Item Type = {FileMenu.Items[0].GetType().Name}");
        };
    }

    private void Expand_Click(object sender, RoutedEventArgs e)
    {
        FileMenu.Expand();
        UpdateStatus();
    }

    private void Collapse_Click(object sender, RoutedEventArgs e)
    {
        FileMenu.Collapse();
        UpdateStatus();
    }

    private void Toggle_Click(object sender, RoutedEventArgs e)
    {
        FileMenu.Toggle();
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        StatusText.Text =
            $"Header = {FileMenu.Header}\n" +
            $"Expanded = {FileMenu.IsExpanded}\n" +
            $"Children = {FileMenu.ItemCount}\n" +
            $"Level = {FileMenu.Level}";
    }
}