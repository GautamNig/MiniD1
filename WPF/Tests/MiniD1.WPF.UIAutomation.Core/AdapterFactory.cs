using MiniD1.WPF.UIAutomation.Core.Adapters.FlaUiAdapter;
using MiniD1.WPF.UIAutomation.Core.Traversal;

namespace MiniD1.WPF.UIAutomation.Core;

internal static class AdapterFactory
{
    public static ITraversal CreateTraversal(int processId)
    {
        return new FlaUiTraversal(processId);
    }
}

// Later
//public static ITraversal CreateTraversal(int processId)
//    {
//        if (Configuration.Engine == AutomationEngine.FlaUI)
//            return new FlaUiTraversal(processId);

//        if (Configuration.Engine == AutomationEngine.WinAppDriver)
//            return new WinAppDriverTraversal(processId);

//        throw new NotSupportedException();
//    }