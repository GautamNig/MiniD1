using System.Drawing;

namespace MiniD1.WPF.UIAutomation.Core;

/// <summary>
/// Represents a generic UI element in the application under test.
/// Provides common actions and properties for interacting with UI controls
/// such as buttons, textboxes, dropdowns, and lists.
/// </summary>
public interface IElement
{
    string GetClassName();

    /// <summary>
    /// Performs a single click action on the element.
    /// </summary>
    void Click();

    /// <summary>
    /// Moves the mouse pointer over the element without clicking.
    /// </summary>
    void Hover();

    /// <summary>
    /// Performs a double-click action on the element.
    /// </summary>
    void DoubleClick();

    /// <summary>
    /// Performs a right-click action on the element.
    /// </summary>
    void RightClick();

    /// <summary>
    /// Selects the element, commonly used for dropdowns or list items.
    /// </summary>
    void Select(string? value = null);

    /// <summary>
    /// Types the specified text into the element, used for textboxes or input fields.
    /// </summary>
    /// <param name="text">The text to type into the element.</param>
    void TypeText(string text);

    /// <summary>
    /// Retrieves the visible text of the element.
    /// </summary>
    /// <returns>The text content of the element.</returns>
    string GetText();

    /// <summary>
    /// Retrieves the name of the element.
    /// </summary>
    /// <returns>The name of the element.</returns>
    string GetName();

    /// <summary>
    /// Gets the HelpText automation attribute of the element.
    /// </summary>
    string GetHelpText();

    /// <summary>
    /// Gets the ItemStatus automation attribute of the element.
    /// </summary>
    string GetItemStatus();

    /// <summary>
    /// Determines whether the element is currently visible in the UI.
    /// </summary>
    /// <returns>True if the element is visible; otherwise, false.</returns>
    bool IsVisible();

    /// <summary>
    /// Determines whether the element is enabled for user interaction.
    /// </summary>
    /// <returns>True if the element is enabled; otherwise, false.</returns>
    bool IsEnabled();

    /// <summary>
    /// Determines whether a checkbox element is checked.
    /// Returns null if the element is not a checkbox or is indeterminate.
    /// </summary>
    bool? IsChecked();

    /// <summary>
    /// Retrieves the bounding rectangle of the element.
    /// </summary>
    RectangleF GetBoundingRectangle();

    /// <summary>
    /// Drags the element vertically by the specified distance in pixels.
    /// Positive values drag downward; negative values drag upward.
    /// </summary>
    /// <param name="verticalDistance">Distance to drag in pixels.</param>
    void DragVertically(int verticalDistance);

    /// <summary>True if this element exposes expand/collapse behavior.</summary>
    bool? IsExpanded();

    /// <summary>
    /// Expands the element if it supports expansion, such as tree items, dropdowns, or collapsible panels.
    /// Implementations should throw <see cref="NotSupportedException"/> if expand/collapse is not supported by the underlying element.
    /// If the element is already expanded or does not support expansion, this method has no effect.
    /// </summary>
    void Expand();

    /// <summary>
    /// Collapses the element. Implementations should throw <see cref="NotSupportedException"/>
    /// if expand/collapse is not supported by the underlying element.
    /// </summary>
    void Collapse();

    /// <summary>
    /// True if this element supports TogglePattern (or equivalent).
    /// </summary>
    bool SupportsToggle { get; }

    /// <summary>
    /// Checks whether a control is toggled. Returns as a nullable bool:
    /// - true  -> On
    /// - false -> Off
    /// - null  -> Indeterminate or pattern not supported
    /// </summary>
    bool? IsToggled();

    /// <summary>
    /// Toggles the element (cycles state). Implementations should throw <see cref="NotSupportedException"/>
    /// if the underlying element does not support toggle operations.
    /// </summary>
    void Toggle();

    /// <summary>
    /// Clears the specified element, used for textboxes or input fields to clear texts.
    /// </summary>
    public void ClearText();
}