namespace MiniD1.WPF.UIAutomation.Core.Traversal;

public interface ITraversal : IDisposable
{
    IElement GetRoot();

    IElement? FindElementByAutomationId(string automationId, IElement? parent = null);

    IElement? FindElementByName(string name, IElement? parent = null);

    IReadOnlyCollection<IElement> GetChildren(IElement parent);

    void DumpTree();
}