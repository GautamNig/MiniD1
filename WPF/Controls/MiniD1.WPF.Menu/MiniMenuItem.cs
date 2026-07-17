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
        }
    }
}