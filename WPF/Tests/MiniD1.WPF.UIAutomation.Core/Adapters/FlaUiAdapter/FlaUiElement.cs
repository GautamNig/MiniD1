using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.Patterns;
using FlaUI.Core.Tools;
using System.Drawing;

namespace MiniD1.WPF.UIAutomation.Core.Adapters.FlaUiAdapter
{
    /// <summary>
    /// FlaUI-based implementation of IElement.
    /// Wraps a FlaUI AutomationElement to perform UI interactions.
    /// </summary>
    internal class FlaUiElement(AutomationElement element) : IElement
    {
        private readonly AutomationElement _el = element ?? throw new ArgumentNullException(nameof(element));
        private const int DefaultTimeOut = 3;

        internal AutomationElement InternalElement => _el;

        public string GetClassName()
        {
            return _el.ClassName;
        }

        public void Click()
        {
            Retry.WhileException(() =>
            {
                _el.Click();
            }, timeout: TimeSpan.FromSeconds(DefaultTimeOut));
        }

        public void Hover()
        {
            var bounds = _el.BoundingRectangle;
            Mouse.Position = bounds.Center();
        }

        public void DoubleClick()
        {
            _el.DoubleClick();
        }

        public void RightClick()
        {
            _el.RightClick();
        }

        public void Select(string? value = null)
        {
            if (_el.AsComboBox() is { } combo)
            {
                if (string.IsNullOrEmpty(value))
                    combo.Expand();
                else
                    combo.Select(value);

                return;
            }

            _el.AsListBoxItem()?.Select();
        }

        public void ClearText()
        {
            ArgumentNullException.ThrowIfNull(_el);

            _el.Focus();
            _el.AsTextBox()?.Enter(string.Empty);
        }

        public void TypeText(string text)
        {
            ArgumentNullException.ThrowIfNull(text);

            _el.Focus();
            _el.AsTextBox()?.Enter(text);
        }

        /// <summary>
        /// Attempts to set focus on the UI element if it is enabled.
        /// </summary>
        private void TryFocus()
        {
            try
            {
                if (_el.IsEnabled)
                    _el.Focus();
            }
            catch
            {
                // Swallow exception 
            }
        }

        public string GetText()
        {
            try
            {
                TryFocus();

                var labelText = _el.AsLabel()?.Text;
                if (!string.IsNullOrWhiteSpace(labelText))
                    return labelText.Trim();

                var textboxText = _el.AsTextBox()?.Text;
                if (!string.IsNullOrWhiteSpace(textboxText))
                    return textboxText.Trim();

                var valueText = _el.Patterns.Value.Pattern?.Value.Value;
                if (!string.IsNullOrWhiteSpace(valueText))
                    return valueText.Trim();

                return _el.Name?.Trim() ?? string.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARN] GetText failed: {ex.Message}");
                return string.Empty;
            }
        }

        public string GetName()
        {
            return _el.Name;
        }

        public string GetHelpText()
        {
            return _el.HelpText;
        }

        public string GetItemStatus()
        {
            return _el.ItemStatus;
        }

        public bool IsVisible()
        {
            return !_el.Properties.IsOffscreen.ValueOrDefault;
        }

        public bool IsEnabled()
        {
            return _el.Properties.IsEnabled.ValueOrDefault;
        }

        public bool? IsChecked()
        {
            return _el.AsCheckBox()?.IsChecked;
        }

        public RectangleF GetBoundingRectangle()
        {
            return _el.BoundingRectangle;
        }

        public void DragVertically(int verticalDistance)
        {
            var rect = _el.BoundingRectangle;
            var startPoint = rect.Center();

            var endPoint = new Point(startPoint.X, startPoint.Y + verticalDistance);

            Mouse.Drag(startPoint, endPoint);
        }

        private IExpandCollapsePattern? ExpandCollapsePattern => _el.Patterns.ExpandCollapse.PatternOrDefault;

        public bool SupportsExpandCollapse => ExpandCollapsePattern != null;

        public bool? IsExpanded()
        {
            if (ExpandCollapsePattern == null) return null;

            var state = ExpandCollapsePattern.ExpandCollapseState.ValueOrDefault;
            return state switch
            {
                FlaUI.Core.Definitions.ExpandCollapseState.Expanded => true,
                FlaUI.Core.Definitions.ExpandCollapseState.Collapsed => false,
                FlaUI.Core.Definitions.ExpandCollapseState.PartiallyExpanded => null,
                _ => null
            };
        }

        public void Expand() => ExpandCollapsePattern?.Expand();

        public void Collapse() => ExpandCollapsePattern?.Collapse();

        private ITogglePattern? TogglePattern => _el.Patterns.Toggle.PatternOrDefault;

        public bool SupportsToggle => TogglePattern != null;

        public bool? IsToggled()
        {
            if (TogglePattern == null) return null;

            return TogglePattern.ToggleState.ValueOrDefault switch
            {
                FlaUI.Core.Definitions.ToggleState.On => true,
                FlaUI.Core.Definitions.ToggleState.Off => false,
                FlaUI.Core.Definitions.ToggleState.Indeterminate => null,
                _ => null
            };
        }

        public void Toggle() => TogglePattern?.Toggle();
    }
}