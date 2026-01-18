namespace SmartChartAddin.Core.Charts;

/// <summary>
/// Represents the Y-axis positions for a waterfall bar.
/// </summary>
public class WaterfallBarPosition
{
    /// <summary>
    /// The calculated point this position is for.
    /// </summary>
    public WaterfallCalculatedPoint CalculatedPoint { get; }

    /// <summary>
    /// The bottom Y position of the bar (lower value).
    /// </summary>
    public double BottomY { get; }

    /// <summary>
    /// The top Y position of the bar (higher value).
    /// </summary>
    public double TopY { get; }

    /// <summary>
    /// The height of the bar (always positive).
    /// </summary>
    public double Height => TopY - BottomY;

    /// <summary>
    /// Index of this bar in the sequence.
    /// </summary>
    public int Index => CalculatedPoint.Index;

    public WaterfallBarPosition(WaterfallCalculatedPoint calculatedPoint, double bottomY, double topY)
    {
        CalculatedPoint = calculatedPoint;
        BottomY = bottomY;
        TopY = topY;
    }
}
