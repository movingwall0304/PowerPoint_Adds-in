namespace SmartChartAddin.Core.Rendering;

/// <summary>
/// Abstraction for rendering shapes. Allows mocking for tests
/// and supporting different rendering targets (PowerPoint, SVG, etc.).
/// </summary>
public interface IShapeRenderer
{
    /// <summary>
    /// Draws a rectangle.
    /// </summary>
    /// <param name="x">Left position in points.</param>
    /// <param name="y">Top position in points.</param>
    /// <param name="width">Width in points.</param>
    /// <param name="height">Height in points.</param>
    /// <param name="fillColor">Fill color in hex format.</param>
    /// <param name="borderColor">Border color in hex format (null for no border).</param>
    /// <param name="borderWidth">Border width in points.</param>
    /// <returns>Shape identifier for later reference.</returns>
    object DrawRectangle(
        double x, double y, double width, double height,
        string fillColor,
        string? borderColor = null,
        double borderWidth = 0);

    /// <summary>
    /// Draws a line.
    /// </summary>
    /// <param name="x1">Start X position.</param>
    /// <param name="y1">Start Y position.</param>
    /// <param name="x2">End X position.</param>
    /// <param name="y2">End Y position.</param>
    /// <param name="color">Line color in hex format.</param>
    /// <param name="width">Line width in points.</param>
    /// <param name="isDashed">Whether the line is dashed.</param>
    /// <returns>Shape identifier.</returns>
    object DrawLine(
        double x1, double y1, double x2, double y2,
        string color,
        double width = 1,
        bool isDashed = false);

    /// <summary>
    /// Draws text.
    /// </summary>
    /// <param name="text">The text content.</param>
    /// <param name="x">X position.</param>
    /// <param name="y">Y position.</param>
    /// <param name="color">Text color in hex format.</param>
    /// <param name="fontSize">Font size in points.</param>
    /// <param name="isBold">Whether the text is bold.</param>
    /// <param name="horizontalAlignment">Horizontal alignment.</param>
    /// <param name="verticalAlignment">Vertical alignment.</param>
    /// <returns>Shape identifier.</returns>
    object DrawText(
        string text,
        double x, double y,
        string color,
        double fontSize = 11,
        bool isBold = false,
        TextAlign horizontalAlignment = TextAlign.Center,
        TextAlign verticalAlignment = TextAlign.Middle);

    /// <summary>
    /// Groups multiple shapes together.
    /// </summary>
    /// <param name="shapeIds">The shape identifiers to group.</param>
    /// <returns>Group identifier.</returns>
    object GroupShapes(params object[] shapeIds);

    /// <summary>
    /// Begins a new drawing session (e.g., selects the target slide).
    /// </summary>
    void BeginDraw();

    /// <summary>
    /// Ends the drawing session.
    /// </summary>
    void EndDraw();
}

/// <summary>
/// Text alignment options.
/// </summary>
public enum TextAlign
{
    Left,
    Center,
    Right,
    Top,
    Middle,
    Bottom
}
