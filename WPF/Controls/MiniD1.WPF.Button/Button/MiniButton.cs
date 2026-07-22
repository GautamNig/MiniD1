using MiniD1.WPF.Button.Automation;
using System.Diagnostics;
using System.Windows;
using System.Windows.Automation.Peers;

namespace MiniD1.WPF.Button.Button
{
    public class MiniButton : System.Windows.Controls.Button
    {
        static MiniButton()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(MiniButton),
                new FrameworkPropertyMetadata(typeof(MiniButton)));
        }

        #region Corner Radius

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(MiniButton),
                new PropertyMetadata(new CornerRadius(4)));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        #endregion

        public static readonly DependencyProperty IconProperty =
                DependencyProperty.Register(
                    nameof(Icon),
                    typeof(object),
                    typeof(MiniButton),
                    new PropertyMetadata(null));

        public object Icon
        {
            get => GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        protected override AutomationPeer OnCreateAutomationPeer()
        {
            Debug.WriteLine("AutomationPeer created");
            return new MiniButtonAutomationPeer(this);
        }
    }
}
