namespace SmartChartAddin.Core.Charts;

/// <summary>
/// Represents a horizontal connector line between two waterfall bars.
/// </summary>
public class WaterfallConnectorLine
{
    /// <summary>
    /// Index of the bar this connector starts from.
    /// </summary>
    public int FromIndex { get; }

    /// <summary>
    /// Index of the bar this connector goes to.
    /// </summary>
    public int ToIndex { get; }

    /// <summary>
    /// The Y position of the connector line.
    /// </summary>
    public double Y { get; }

    public WaterfallConnectorLine(int fromIndex, int toIndex, double y)
    {
        FromIndex = fromIndex;
        ToIndex = toIndex;
        Y = y;
    }
}
