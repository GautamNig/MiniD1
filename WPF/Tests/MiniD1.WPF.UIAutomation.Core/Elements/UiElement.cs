namespace MiniD1.WPF.UIAutomation.Core.Elements;

public abstract class UiElement
{
    protected UiElement(IElement element)
    {
        Element = element;
    }

    protected IElement Element { get; }
}