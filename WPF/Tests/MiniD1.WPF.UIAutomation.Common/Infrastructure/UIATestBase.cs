using MiniD1.WPF.UIAutomation.Core;
using NUnit.Framework;

namespace MiniD1.WPF.Button.UITests;

public abstract class UIATestBase
{
    protected UiProcessManager Manager { get; private set; } = null!;

    [SetUp]
    public void SetUp()
    {
        Manager = new UiProcessManager();
    }

    [TearDown]
    public void TearDown()
    {
        Manager.Dispose();
    }
}