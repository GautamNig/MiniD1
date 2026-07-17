using MiniD1.WPF.Core;
using System.Windows;

namespace MiniD1.WPF.Menu
{
    public class MiniHierarchicalPresenter : MiniHeaderedItemsControl
    {
        static MiniHierarchicalPresenter()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(MiniHierarchicalPresenter),
                new FrameworkPropertyMetadata(typeof(MiniHierarchicalPresenter)));
        }

        public void AddChild(MiniHierarchicalPresenter child)
        {
            ArgumentNullException.ThrowIfNull(child);

            if (child.ParentItem != null)
            {
                throw new InvalidOperationException(
                    "The item already belongs to another parent.");
            }

            AddItem(child);
            child.ParentItem = this;
        }

        public bool RemoveChild(MiniHierarchicalPresenter child)
        {
            ArgumentNullException.ThrowIfNull(child);

            if (child.ParentItem != this)
            {
                return false;
            }

            child.ParentItem = null;

            return RemoveItem(child);
        }

        public void Expand()
        {
            IsExpanded = true;
        }

        public void Collapse()
        {
            IsExpanded = false;
        }

        public void Toggle()
        {
            IsExpanded = !IsExpanded;
        }

        public MiniHierarchicalPresenter? ParentItem { get; internal set; }

        public bool IsExpanded { get; set; }

        public int Level =>
            ParentItem == null ? 0 : ParentItem.Level + 1;
    }
}
