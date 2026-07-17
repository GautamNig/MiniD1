using System.Windows;
using System.Windows.Controls;

namespace MiniD1.WPF.Core;

// Imagine we later create: MiniMenuItem, MiniTreeView ,MiniRibbonGroup ,MiniAccordion. Every one of them contains items.

public class MiniItemsControl : ItemsControl
{
    static MiniItemsControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(MiniItemsControl),
            new FrameworkPropertyMetadata(typeof(MiniItemsControl)));
    }

    public int ItemCount => Items.Count;

    public void AddItem(object item)
    {
        ArgumentNullException.ThrowIfNull(item);

        Items.Add(item);
    }

    public bool RemoveItem(object item)
    {
        if (Items.Contains(item))
        {
            Items.Remove(item);
            return true;
        }

        return false;
    }

    public void ClearItems()
    {
        Items.Clear();
    }
}