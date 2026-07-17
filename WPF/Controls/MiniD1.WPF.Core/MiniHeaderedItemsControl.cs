using System.Windows;

namespace MiniD1.WPF.Core;

public class MiniHeaderedItemsControl : MiniItemsControl
{
    static MiniHeaderedItemsControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(MiniHeaderedItemsControl),
            new FrameworkPropertyMetadata(typeof(MiniHeaderedItemsControl)));
    }

    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(
            nameof(Header),
            typeof(string),
            typeof(MiniHeaderedItemsControl),
            new FrameworkPropertyMetadata(
                string.Empty,
                FrameworkPropertyMetadataOptions.AffectsMeasure |
                FrameworkPropertyMetadataOptions.AffectsRender,
                OnHeaderChanged));

    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    private static void OnHeaderChanged(
    DependencyObject d,
    DependencyPropertyChangedEventArgs e)
    {
        var control = (MiniHeaderedItemsControl)d;

        control.OnHeaderChanged(
            (string)e.OldValue,
            (string)e.NewValue);
    }

    protected virtual void OnHeaderChanged(
        string oldValue,
        string newValue)
    {
    }
}