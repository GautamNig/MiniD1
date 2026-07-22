using MiniD1.WPF.UIAutomation.Common.Constants;
using MiniD1.WPF.UIAutomation.Core;
using MiniD1.WPF.UIAutomation.Core.Elements;

namespace MiniD1.WPF.Button.UITests;

public class CanLaunchSimpleButtonWindowTests : UIATestBase
{
    [Test]
    public void CanGetRootWindow()
    {
        WindowElement window = Manager.Run(WindowNames.SimpleButtonWindow);

        Assert.That(window, Is.Not.Null);
    }

    [Test]
    public void ButtonClick_ChangesWindowTitle()
    {
        WindowElement window = Manager.Run(WindowNames.SimpleButtonWindow);

        ButtonElement? button = window.FindButtonByAutomationId("btnClick");

        button?.Click();

        Assert.That(
            UiWaiter.WaitUntil(() => window.Title == "Clicked"),
            Is.True);

        Assert.That(window.Title, Is.EqualTo("Clicked"));
    }

    [Test]
    public void MiniButton_ReturnsCustomHelpText()
    {
        WindowElement window = Manager.Run(WindowNames.SimpleButtonWindow);

        ButtonElement? button = window.FindButtonByAutomationId("btnClick");

        Assert.That(button, Is.Not.Null);

        Assert.That(button!.HelpText,
            Is.EqualTo("MiniButton HelpText"));
    }
}