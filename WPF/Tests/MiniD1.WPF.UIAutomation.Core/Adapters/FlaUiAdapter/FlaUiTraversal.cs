using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using MiniD1.WPF.UIAutomation.Core.Traversal;
using System.Diagnostics;

namespace MiniD1.WPF.UIAutomation.Core.Adapters.FlaUiAdapter
{
    internal class FlaUiTraversal : ITraversal
    {
        private readonly Application _app;
        private readonly UIA3Automation _automation;
        private Window? _mainWindow;

        public FlaUiTraversal(int processId)
        {
            if (processId == 0)
                throw new ArgumentException("Process Id should have a value.", nameof(processId));

            // Attach to the already running TestHost process.
            _app = Application.Attach(Process.GetProcessById(processId));

            // Create the Windows UI Automation engine.
            _automation = new UIA3Automation();

            // Wait until the application's main window is fully initialized.
            WaitForMainWindow();
        }

        /// <summary>
        /// Waits until the application's main window has been created.
        /// </summary>
        private void WaitForMainWindow()
        {
            bool initialized = UiWaiter.WaitUntil(() =>
            {
                _mainWindow = _app.GetMainWindow(_automation);

                if (_mainWindow == null)
                    return false;

                // Wait until at least one client control exists
                return _mainWindow.FindFirstDescendant() != null;
            });

            if (!initialized)
            {
                throw new InvalidOperationException(
                    "Unable to initialize application's main window.");
            }
        }

        public void Dispose()
        {
            _automation.Dispose();
        }

        public IElement GetRoot()
        {
            if (_mainWindow == null)
                throw new InvalidOperationException("Main window is not initialized.");

            return new FlaUiElement(_mainWindow);
        }

        public IElement? FindElementByAutomationId(string automationId, IElement? parent = null)
        {
            if (string.IsNullOrWhiteSpace(automationId))
                throw new ArgumentNullException(nameof(automationId));

            var root = parent == null
                ? _mainWindow
                : GetInternalElement(parent);

            return UiWaiter.WaitForRenderedElement(() =>
            {
                var root = parent == null
                    ? _mainWindow
                    : GetInternalElement(parent);

                var element = root?.FindFirstDescendant(cf => cf.ByAutomationId(automationId));

                return element == null
                    ? null
                    : new FlaUiElement(element);
            });
        }

        public IElement? FindElementByName(string name, IElement? parent = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name));

            var root = parent == null
                ? _mainWindow
                : GetInternalElement(parent);

            var element = root?.FindFirstDescendant(cf => cf.ByName(name));

            return element == null
                ? null
                : new FlaUiElement(element);
        }

        public IReadOnlyCollection<IElement> GetChildren(IElement parent)
        {
            var internalElement = GetInternalElement(parent);

            return internalElement
                .FindAllChildren()
                .Select(e => (IElement)new FlaUiElement(e))
                .ToList();
        }

        private static AutomationElement GetInternalElement(IElement element)
        {
            if (element is not FlaUiElement flaUiElement)
                throw new ArgumentException(nameof(element));

            return flaUiElement.InternalElement;
        }

        public void DumpTree()
        {
            Dump(_mainWindow!, 0);
        }

        private void Dump(AutomationElement element, int level)
        {
            System.Diagnostics.Debug.WriteLine(
                $"{new string(' ', level * 2)}{element.ControlType} | '{element.Name}'");

            foreach (var child in element.FindAllChildren())
            {
                Dump(child, level + 1);
            }
        }
    }
}