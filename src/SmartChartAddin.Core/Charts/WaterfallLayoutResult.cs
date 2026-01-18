using System.Collections.Generic;

namespace SmartChartAddin.Core.Charts;

/// <summary>
/// The complete layout result for a waterfall chart, ready for rendering.
/// </summary>
public class WaterfallLayoutResult
{
    /// <summary>
    /// The rendered bars with pixel coordinates.
    /// </summary>
    public List<RenderedBar> Bars { get; set; } = new List<RenderedBar>();

    /// <summary>
    /// The connector lines between bars.
    /// </summary>
    public List<RenderedConnector> Connectors { get; set; } = new List<RenderedConnector>();

    /// <summary>
    /// The labels for categories and values.
    /// </summary>
    public List<RenderedLabel> Labels { get; set; } = new List<RenderedLabel>();

    /// <summary>
    /// The chart bounds.
    /// </summary>
    public ChartBounds Bounds { get; set; } = new ChartBounds();
}

/// <summary>
/// Represents a rendered bar with absolute coordinates.
/// </summary>
public class RenderedBar
{
    /// <summary>
    /// Left X position in points.
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// Top Y position in points.
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// Width of the bar in points.
    /// </summary>
    public double Width { get; set; }

    /// <summary>
    /// Height of the bar in points.
    /// </summary>
    public double Height { get; set; }

    /// <summary>
    /// Fill color in hex format (e.g., "#4CAF50").
    /// </summary>
    public string FillColor { get; set; } = WaterfallColors.Start;

    /// <summary>
    /// The original calculated point.
    /// </summary>
    public WaterfallCalculatedPoint? CalculatedPoint { get; set; }

    /// <summary>
    /// Index of this bar.
    /// </summary>
    public int Index { get; set; }
}

/// <summary>
/// Represents a connector line between bars.
/// </summary>
public class RenderedConnector
{
    /// <summary>
    /// Start X position in points.
    /// </summary>
    public double X1 { get; set; }

    /// <summary>
    /// Start Y position in points.
    /// </summary>
    public double Y1 { get; set; }

    /// <summary>
    /// End X position in points.
    /// </summary>
    public double X2 { get; set; }

    /// <summary>
    /// End Y position in points.
    /// </summary>
    public double Y2 { get; set; }

    /// <summary>
    /// Line color in hex format.
    /// </summary>
    public string Color { get; set; } = WaterfallColors.Connector;

    /// <summary>
    /// Line width in points.
    /// </summary>
    public double LineWidth { get; set; } = 1.0;

    /// <summary>
    /// Whether the line is dashed.
    /// </summary>
    public bool IsDashed { get; set; } = true;
}

/// <summary>
/// Represents a label (category or value).
/// </summary>
public class RenderedLabel
{
    /// <summary>
    /// X position of the label anchor point.
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// Y position of the label anchor point.
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// The category text (e.g., "Revenue").
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// The value text (e.g., "+50" or "100").
    /// </summary>
    public string ValueText { get; set; } = string.Empty;

    /// <summary>
    /// Text color in hex format.
    /// </summary>
    public string Color { get; set; } = WaterfallColors.LabelText;

    /// <summary>
    /// Horizontal alignment (Left, Center, Right).
    /// </summary>
    public TextAlignment HorizontalAlignment { get; set; } = TextAlignment.Center;

    /// <summary>
    /// Vertical alignment (Top, Middle, Bottom).
    /// </summary>
    public TextAlignment VerticalAlignment { get; set; } = TextAlignment.Middle;

    /// <summary>
    /// Whether this is a value label (displayed on bar) or category label (below bar).
    /// </summary>
    public bool IsValueLabel { get; set; }

    /// <summary>
    /// Index of the bar this label belongs to.
    /// </summary>
    public int BarIndex { get; set; }
}

/// <summary>
/// Text alignment options.
/// </summary>
public enum TextAlignment
{
    Left,
    Center,
    Right,
    Top,
    Middle,
    Bottom
}

/// <summary>
/// Represents the bounds of the chart area.
/// </summary>
public class ChartBounds
{
    public double Left { get; set; }
    public double Top { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    public double Right => Left + Width;
    public double Bottom => Top + Height;
}
