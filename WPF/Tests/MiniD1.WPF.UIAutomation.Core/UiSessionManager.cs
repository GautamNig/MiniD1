using MiniD1.WPF.UIAutomation.Core.Adapters.DriverAdapter;
using MiniD1.WPF.UIAutomation.Core.Elements;
using MiniD1.WPF.UIAutomation.Core.Traversal;

namespace MiniD1.WPF.UIAutomation.Core;

public sealed class UiSessionManager
{
    public WindowElement MainWindow => new WindowElement(Traversal.GetRoot(), Traversal);

    private static readonly Lazy<UiSessionManager> _instance =
        new(() => new UiSessionManager());

    private UiDriver? _uiDriver;

    private bool _isInitialized;

    public static UiSessionManager Instance => _instance.Value;

    public ITraversal Traversal =>
    _uiDriver?.Traversal
        ?? throw new InvalidOperationException();

    public void InitializeProcess(int processId)
    {
        if (_isInitialized)
            return;

        _uiDriver = new UiDriver();

        _uiDriver.SetUp(processId);

        _isInitialized = true;
    }

    public void TearDown()
    {
        _uiDriver?.TearDown();
        _isInitialized = false;
    }

    private UiSessionManager()
    {
    }
}