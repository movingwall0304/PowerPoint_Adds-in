using System;

namespace SmartChartAddin.Core.Data.Models;

/// <summary>
/// Represents a single data point in a waterfall chart.
/// </summary>
public class WaterfallDataPoint
{
    /// <summary>
    /// The label displayed for this data point.
    /// </summary>
    public string Label { get; }

    /// <summary>
    /// The numeric value. Positive for increases, negative for decreases.
    /// </summary>
    public double Value { get; set; }

    /// <summary>
    /// The type of this data point (Start, Delta, Subtotal, Total).
    /// </summary>
    public WaterfallType Type { get; }

    /// <summary>
    /// Returns true if the value is positive or zero.
    /// </summary>
    public bool IsPositive => Value >= 0;

    /// <summary>
    /// Returns true if this data point's value is automatically calculated
    /// (Subtotal or Total types).
    /// </summary>
    public bool IsCalculated => Type == WaterfallType.Subtotal || Type == WaterfallType.Total;

    /// <summary>
    /// Creates a new waterfall data point.
    /// </summary>
    /// <param name="label">The label for this data point. Cannot be null or whitespace.</param>
    /// <param name="value">The numeric value.</param>
    /// <param name="type">The type of data point.</param>
    /// <exception cref="ArgumentException">Thrown when label is null, empty, or whitespace.</exception>
    public WaterfallDataPoint(string label, double value, WaterfallType type)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            throw new ArgumentException("Label cannot be null or whitespace.", nameof(label));
        }

        Label = label;
        Value = value;
        Type = type;
    }
}
