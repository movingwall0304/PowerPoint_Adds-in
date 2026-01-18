using SmartChartAddin.Core.Data.Models;

namespace SmartChartAddin.Core.Charts;

/// <summary>
/// Represents a waterfall data point with calculated running total.
/// </summary>
public class WaterfallCalculatedPoint
{
    /// <summary>
    /// The original data point.
    /// </summary>
    public WaterfallDataPoint DataPoint { get; }

    /// <summary>
    /// The running total up to and including this point.
    /// </summary>
    public double RunningTotal { get; }

    /// <summary>
    /// The running total before this point (previous bar's end position).
    /// </summary>
    public double PreviousTotal { get; }

    /// <summary>
    /// Index of this point in the sequence.
    /// </summary>
    public int Index { get; }

    public WaterfallCalculatedPoint(
        WaterfallDataPoint dataPoint,
        double runningTotal,
        double previousTotal,
        int index)
    {
        DataPoint = dataPoint;
        RunningTotal = runningTotal;
        PreviousTotal = previousTotal;
        Index = index;
    }
}
