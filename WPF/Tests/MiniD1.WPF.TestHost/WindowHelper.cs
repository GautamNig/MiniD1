using MiniD1.WPF.TestHost.Button;
using MiniD1.WPF.UIAutomation.Common.Constants;

namespace MiniD1.WPF.TestHost;

public static class WindowHelper
{
    public static IReadOnlyDictionary<string, Type> Windows { get; } =
        new Dictionary<string, Type>
        {
            { WindowNames.SimpleButtonWindow, typeof(SimpleButtonWindow) }
        };
}