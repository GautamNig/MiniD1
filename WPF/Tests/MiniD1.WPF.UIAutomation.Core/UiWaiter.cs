using System.Diagnostics;

namespace MiniD1.WPF.UIAutomation.Core;

public static class UiWaiter
{
    #region Private constants
    private const int DefaultTimeoutSeconds = 30;
    private const int DefaultPollIntervalMilliseconds = 200;

    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(DefaultTimeoutSeconds);
    private static readonly TimeSpan DefaultPollInterval = TimeSpan.FromMilliseconds(DefaultPollIntervalMilliseconds);
    #endregion

    /// <summary>
    /// Waits until the element returned by <paramref name="findFunc"/> is found and fully rendered.
    /// Fully rendered means the element exists, is visible, and has a non-empty bounding rectangle.
    /// </summary>
    /// <param name="findFunc">A function that attempts to locate the element. Can return <c>null</c> if the element is not yet available.</param>
    /// <param name="timeout">Maximum time to wait. Defaults to 30 seconds.</param>
    /// <returns>The fully rendered <see cref="IElement"/> if found within the timeout.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="findFunc"/> is <c>null</c>.</exception>
    /// <exception cref="TimeoutException">Thrown if the element is not found or rendered within the timeout period.</exception>
    public static IElement? WaitForRenderedElement(
        Func<IElement?> findFunc,
        TimeSpan? timeout = null)
    {
        Debug.WriteLine($"[UiWaiter] Waiting for rendered element...{findFunc}");

        ArgumentNullException.ThrowIfNull(findFunc);

        IElement? element = null;

        bool isRendered = WaitUntil(
            () =>
            {
                element = findFunc();
                return IsRendered(element);
            },
            timeout ?? DefaultTimeout
        );

        if (!isRendered)
            throw new TimeoutException("Element was not rendered within the timeout.");

        return element;
    }

    /// <summary>
    /// Waits until the specified condition returns <c>true</c> or the timeout is reached.
    /// Retries periodically at the specified polling interval and ignores transient UI exceptions.
    /// </summary>
    /// <param name="condition">A function that returns <c>true</c> when the wait should end.</param>
    /// <param name="timeout">The maximum duration to wait for the condition to become true.</param>
    /// <param name="pollInterval">Optional interval between retries. Defaults to 200 milliseconds.</param>
    /// <returns><c>true</c> if the condition became true within the timeout; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="condition"/> is <c>null</c>.</exception>
    public static bool WaitUntil(
        Func<bool> condition,
        TimeSpan? timeout = null,
        TimeSpan? pollInterval = null)
    {
        ArgumentNullException.ThrowIfNull(condition);

        var sw = Stopwatch.StartNew();

        while (sw.Elapsed < (timeout ?? DefaultTimeout))
        {
            try
            {
                if (condition())
                    return true;
            }
            catch
            {
                // Intentionally swallowing all exceptions to handle transient UIA failures.
                // Caller must rely on timeout result.
            }

            Thread.Sleep(pollInterval ?? DefaultPollInterval);
        }

        return false;
    }

    /// <summary>
    /// Determines whether the specified element is rendered.
    /// An element is considered rendered if it is not null, visible, and has a non-empty bounding rectangle.
    /// </summary>
    /// <param name="element">The element to check.</param>
    /// <returns><c>true</c> if the element is rendered; otherwise, <c>false</c>.</returns>
    public static bool IsRendered(IElement? element)
    {
        if (element == null)
            return false;

        var rect = element.GetBoundingRectangle();

        return !rect.IsEmpty && rect.Width > 0 && rect.Height > 0 && element.IsVisible();
    }
}