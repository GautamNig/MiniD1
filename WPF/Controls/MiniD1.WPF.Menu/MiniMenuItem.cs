using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MiniD1.WPF.Menu
{
    [TemplatePart(Name = "PART_Border", Type = typeof(Border))]
    public class MiniMenuItem : MiniHierarchicalPresenter
    {
        private Border? _border;
        static MiniMenuItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MiniMenuItem),
                new FrameworkPropertyMetadata(typeof(MiniMenuItem)));
        }

        public ICommand? Command
        {
            get;
            set;
        }

        public void Click()
        {
            if (Command?.CanExecute(null) == true)
            {
                Command.Execute(null);
            }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _border = GetTemplateChild("PART_Border") as Border;
            Debug.WriteLine($"OnApplyTemplate: {Header}");
        }

        protected override Size ArrangeOverride(Size arrangeBounds)
        {
            Debug.WriteLine(
                $"Arrange: {Header} Size={arrangeBounds}");

            return base.ArrangeOverride(arrangeBounds);
        }

        protected override bool IsItemItsOwnContainerOverride(object item)
        {
            return item is MiniMenuItem;
        }

        protected override DependencyObject GetContainerForItemOverride()
        {
            return new MiniMenuItem();
        }

        protected override Size MeasureOverride(Size constraint)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Measure: Header={Header}, Items={Items.Count}");

            return base.MeasureOverride(constraint);
        }
    }
}