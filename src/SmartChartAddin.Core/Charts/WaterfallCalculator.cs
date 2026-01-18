using System;
using System.Collections.Generic;
using SmartChartAddin.Core.Data.Models;

namespace SmartChartAddin.Core.Charts;

/// <summary>
/// Calculates running totals, bar positions, and connector lines for waterfall charts.
/// </summary>
public static class WaterfallCalculator
{
    /// <summary>
    /// Calculates running totals for each data point in the waterfall sequence.
    /// Also updates the Value property for Subtotal and Total types.
    /// </summary>
    /// <param name="dataPoints">The waterfall data points.</param>
    /// <returns>List of calculated points with running totals.</returns>
    public static List<WaterfallCalculatedPoint> CalculateRunningTotals(List<WaterfallDataPoint> dataPoints)
    {
        if (dataPoints == null || dataPoints.Count == 0)
        {
            return new List<WaterfallCalculatedPoint>();
        }

        var result = new List<WaterfallCalculatedPoint>();
        double runningTotal = 0;
        double previousTotal = 0;

        for (int i = 0; i < dataPoints.Count; i++)
        {
            var point = dataPoints[i];
            previousTotal = runningTotal;

            switch (point.Type)
            {
                case WaterfallType.Start:
                    runningTotal = point.Value;
                    break;

                case WaterfallType.Delta:
                    runningTotal += point.Value;
                    break;

                case WaterfallType.Subtotal:
                    // Update the data point's value to the current running total
                    point.Value = runningTotal;
                    break;

                case WaterfallType.Total:
                    // Update the data point's value to the current running total
                    point.Value = runningTotal;
                    break;
            }

            result.Add(new WaterfallCalculatedPoint(point, runningTotal, previousTotal, i));
        }

        return result;
    }

    /// <summary>
    /// Calculates the Y-axis positions for each bar in the waterfall chart.
    /// </summary>
    /// <param name="calculatedPoints">The calculated points with running totals.</param>
    /// <returns>List of bar positions.</returns>
    public static List<WaterfallBarPosition> CalculateBarPositions(List<WaterfallCalculatedPoint> calculatedPoints)
    {
        if (calculatedPoints == null || calculatedPoints.Count == 0)
        {
            return new List<WaterfallBarPosition>();
        }

        var positions = new List<WaterfallBarPosition>();

        foreach (var point in calculatedPoints)
        {
            double bottomY, topY;

            switch (point.DataPoint.Type)
            {
                case WaterfallType.Start:
                case WaterfallType.Subtotal:
                case WaterfallType.Total:
                    // These bars start from 0 (or baseline)
                    bottomY = 0;
                    topY = point.RunningTotal;
                    break;

                case WaterfallType.Delta:
                    if (point.DataPoint.Value >= 0)
                    {
                        // Positive delta: bar goes up from previous total
                        bottomY = point.PreviousTotal;
                        topY = point.RunningTotal;
                    }
                    else
                    {
                        // Negative delta: bar goes down from previous total
                        bottomY = point.RunningTotal;
                        topY = point.PreviousTotal;
                    }
                    break;

                default:
                    bottomY = 0;
                    topY = point.RunningTotal;
                    break;
            }

            positions.Add(new WaterfallBarPosition(point, bottomY, topY));
        }

        return positions;
    }

    /// <summary>
    /// Calculates the connector lines between adjacent bars.
    /// Connectors are horizontal lines that show the flow from one bar to the next.
    /// </summary>
    /// <param name="barPositions">The bar positions.</param>
    /// <returns>List of connector lines.</returns>
    public static List<WaterfallConnectorLine> CalculateConnectorLines(List<WaterfallBarPosition> barPositions)
    {
        if (barPositions == null || barPositions.Count < 2)
        {
            return new List<WaterfallConnectorLine>();
        }

        var connectors = new List<WaterfallConnectorLine>();

        for (int i = 0; i < barPositions.Count - 1; i++)
        {
            var currentBar = barPositions[i];
            var nextBar = barPositions[i + 1];

            // The connector Y position is at the running total of the current bar
            double connectorY = currentBar.CalculatedPoint.RunningTotal;

            connectors.Add(new WaterfallConnectorLine(i, i + 1, connectorY));
        }

        return connectors;
    }
}
