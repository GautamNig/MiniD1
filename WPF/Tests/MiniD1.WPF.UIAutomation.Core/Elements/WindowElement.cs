using MiniD1.WPF.UIAutomation.Core.Traversal;

namespace MiniD1.WPF.UIAutomation.Core.Elements;

public class WindowElement : UiElement
{
    private readonly ITraversal _traversal;
    public string Title => Element.GetName();

    public WindowElement(
        IElement element,
        ITraversal traversal)
        : base(element)
    {
        _traversal = traversal;
    }

    public ButtonElement? FindButtonByAutomationId(string automationId)
    {
        IElement? element = UiSessionManager.Instance.Traversal
            .FindElementByAutomationId(automationId, Element);

        return element == null
            ? null
            : new ButtonElement(element);
    }
}