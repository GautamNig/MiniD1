using System.Windows;
using System.Windows.Controls;

namespace MiniD1.WPF.Core
{
    public class MiniControl : Control
    {
        static MiniControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MiniControl), new FrameworkPropertyMetadata(typeof(MiniControl)));
        }
    }
}