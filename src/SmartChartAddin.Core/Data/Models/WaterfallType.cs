namespace SmartChartAddin.Core.Data.Models;

/// <summary>
/// Defines the type of a waterfall chart data point.
/// </summary>
public enum WaterfallType
{
    /// <summary>
    /// Starting value (e.g., initial revenue)
    /// </summary>
    Start,

    /// <summary>
    /// Delta value representing increase or decrease
    /// </summary>
    Delta,

    /// <summary>
    /// Subtotal - automatically calculated intermediate sum
    /// </summary>
    Subtotal,

    /// <summary>
    /// Total - automatically calculated final sum
    /// </summary>
    Total
}
