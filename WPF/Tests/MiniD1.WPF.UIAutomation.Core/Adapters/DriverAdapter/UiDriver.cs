using MiniD1.WPF.UIAutomation.Core.Traversal;

namespace MiniD1.WPF.UIAutomation.Core.Adapters.DriverAdapter;

public class UiDriver
{
    private ITraversal? _traversal;

    internal ITraversal Traversal =>
    _traversal ?? throw new InvalidOperationException();

    public void SetUp(int processId)
    {
        _traversal = AdapterFactory.CreateTraversal(processId);
        _traversal.DumpTree();
    }

    public void TearDown()
    {
        _traversal?.Dispose();
    }
}