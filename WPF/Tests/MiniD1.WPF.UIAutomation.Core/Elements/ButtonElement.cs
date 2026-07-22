namespace MiniD1.WPF.UIAutomation.Core.Elements;

public class ButtonElement : UiElement
{
    public ButtonElement(IElement element)
        : base(element)
    {
    }

    public void Click()
    {
        Element.Click();
    }

    public string Name => Element.GetName();

    public string ClassName => Element.GetClassName();

    public bool IsEnabled => Element.IsEnabled();

    public string HelpText => Element.GetHelpText();
}