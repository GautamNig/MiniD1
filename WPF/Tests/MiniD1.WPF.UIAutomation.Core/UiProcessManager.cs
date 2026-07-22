using MiniD1.WPF.UIAutomation.Core.Elements;
using System.Diagnostics;

namespace MiniD1.WPF.UIAutomation.Core;

public class UiProcessManager : IDisposable
{
    private Process? _process;
    private const string TestHostPath =
    @"..\..\..\..\MiniD1.WPF.TestHost\bin\Debug\net10.0-windows\MiniD1.WPF.TestHost.exe";

    public WindowElement Run(string windowName)
    {
        var fullPath = Path.GetFullPath(TestHostPath);
        Console.WriteLine(fullPath);
        var processStartInfo = new ProcessStartInfo
        {
            FileName = fullPath,
            Arguments = windowName,
            UseShellExecute = false
        };

        _process = Process.Start(processStartInfo);


        if (_process == null)
        {
            throw new InvalidOperationException(
                $"Unable to start '{windowName}'.");
        }

        UiSessionManager.Instance.InitializeProcess(_process.Id);

        return UiSessionManager.Instance.MainWindow;
    }

    public void Dispose()
    {
        UiSessionManager.Instance.TearDown();

        if (_process is null)
            return;

        if (!_process.HasExited)
            _process.Kill();

        _process.Dispose();
        _process = null;
    }
}