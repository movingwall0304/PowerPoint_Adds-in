using System;
using System.Collections.Generic;
using System.Linq;
using SmartChartAddin.Core.Data.Models;

namespace SmartChartAddin.Core.Charts;

/// <summary>
/// Converts waterfall chart data into pixel-based layout for rendering.
/// </summary>
public static class WaterfallLayoutEngine
{
    /// <summary>
    /// Calculates the complete layout for a waterfall chart.
    /// </summary>
    /// <param name="dataPoints">The waterfall data points.</param>
    /// <param name="options">Layout options.</param>
    /// <returns>Complete layout with pixel coordinates.</returns>
    public static WaterfallLayoutResult CalculateLayout(
        List<WaterfallDataPoint> dataPoints,
        WaterfallLayoutOptions options)
    {
        if (dataPoints == null || dataPoints.Count == 0)
        {
            return new WaterfallLayoutResult();
        }

        // Step 1: Calculate running totals
        var calculatedPoints = WaterfallCalculator.CalculateRunningTotals(dataPoints);

        // Step 2: Calculate bar positions (in data coordinates)
        var barPositions = WaterfallCalculator.CalculateBarPositions(calculatedPoints);

        // Step 3: Calculate connector lines
        var connectorLines = WaterfallCalculator.CalculateConnectorLines(barPositions);

        // Step 4: Find the data range for scaling
        var (minValue, maxValue) = FindDataRange(barPositions);

        // Step 5: Calculate drawing area (excluding label area)
        var drawingArea = new ChartBounds
        {
            Left = options.ChartLeft,
            Top = options.ChartTop + options.VerticalPadding,
            Width = options.ChartWidth,
            Height = options.ChartHeight - options.VerticalPadding - options.LabelAreaHeight
        };

        // Step 6: Calculate bar width and spacing
        int barCount = dataPoints.Count;
        double totalBarArea = drawingArea.Width - (options.BarSpacing * (barCount + 1));
        double barWidth = (totalBarArea / barCount) * options.BarWidthRatio;
        double slotWidth = drawingArea.Width / barCount;

        // Step 7: Create scale function (flipped Y axis - 0 at bottom)
        Func<double, double> scaleY = (dataValue) =>
        {
            double normalizedValue = (dataValue - minValue) / (maxValue - minValue);
            // Flip: higher values should be higher on screen (lower Y)
            return drawingArea.Top + drawingArea.Height * (1 - normalizedValue);
        };

        // Step 8: Build rendered bars
        var renderedBars = new List<RenderedBar>();
        for (int i = 0; i < barPositions.Count; i++)
        {
            var barPos = barPositions[i];
            var dataPoint = barPos.CalculatedPoint.DataPoint;

            double barX = drawingArea.Left + (slotWidth * i) + (slotWidth - barWidth) / 2;
            double barTopY = scaleY(barPos.TopY);
            double barBottomY = scaleY(barPos.BottomY);
            double barHeight = Math.Abs(barBottomY - barTopY);

            renderedBars.Add(new RenderedBar
            {
                X = barX,
                Y = Math.Min(barTopY, barBottomY),
                Width = barWidth,
                Height = barHeight,
                FillColor = GetBarColor(dataPoint),
                CalculatedPoint = barPos.CalculatedPoint,
                Index = i
            });
        }

        // Step 9: Build rendered connectors
        var renderedConnectors = new List<RenderedConnector>();
        for (int i = 0; i < connectorLines.Count; i++)
        {
            var connector = connectorLines[i];
            var fromBar = renderedBars[connector.FromIndex];
            var toBar = renderedBars[connector.ToIndex];
            double connectorY = scaleY(connector.Y);

            renderedConnectors.Add(new RenderedConnector
            {
                X1 = fromBar.X + fromBar.Width,
                Y1 = connectorY,
                X2 = toBar.X,
                Y2 = connectorY,
                Color = WaterfallColors.Connector,
                IsDashed = true
            });
        }

        // Step 10: Build labels
        var renderedLabels = new List<RenderedLabel>();
        for (int i = 0; i < calculatedPoints.Count; i++)
        {
            var point = calculatedPoints[i];
            var bar = renderedBars[i];

            // Category label (below bar)
            if (options.ShowCategoryLabels)
            {
                renderedLabels.Add(new RenderedLabel
                {
                    X = bar.X + bar.Width / 2,
                    Y = drawingArea.Top + drawingArea.Height + 10,
                    Text = point.DataPoint.Label,
                    ValueText = FormatValue(point.DataPoint),
                    Color = WaterfallColors.LabelText,
                    HorizontalAlignment = TextAlignment.Center,
                    VerticalAlignment = TextAlignment.Top,
                    IsValueLabel = false,
                    BarIndex = i
                });
            }

            // Value label (on bar)
            if (options.ShowValueLabels)
            {
                renderedLabels.Add(new RenderedLabel
                {
                    X = bar.X + bar.Width / 2,
                    Y = bar.Y + bar.Height / 2,
                    Text = point.DataPoint.Label,
                    ValueText = FormatValue(point.DataPoint),
                    Color = WaterfallColors.ValueTextLight,
                    HorizontalAlignment = TextAlignment.Center,
                    VerticalAlignment = TextAlignment.Middle,
                    IsValueLabel = true,
                    BarIndex = i
                });
            }
        }

        return new WaterfallLayoutResult
        {
            Bars = renderedBars,
            Connectors = renderedConnectors,
            Labels = renderedLabels,
            Bounds = new ChartBounds
            {
                Left = options.ChartLeft,
                Top = options.ChartTop,
                Width = options.ChartWidth,
                Height = options.ChartHeight
            }
        };
    }

    /// <summary>
    /// Finds the minimum and maximum values for scaling.
    /// </summary>
    private static (double min, double max) FindDataRange(List<WaterfallBarPosition> barPositions)
    {
        if (barPositions.Count == 0)
        {
            return (0, 100);
        }

        double min = 0; // Always include 0 as baseline
        double max = 0;

        foreach (var bar in barPositions)
        {
            min = Math.Min(min, Math.Min(bar.BottomY, bar.TopY));
            max = Math.Max(max, Math.Max(bar.BottomY, bar.TopY));
        }

        // Add some padding
        double range = max - min;
        double padding = range * 0.1;
        min -= padding;
        max += padding;

        // Ensure we have a valid range
        if (Math.Abs(max - min) < 0.001)
        {
            max = min + 100;
        }

        return (min, max);
    }

    /// <summary>
    /// Gets the appropriate fill color for a data point.
    /// </summary>
    private static string GetBarColor(WaterfallDataPoint dataPoint)
    {
        return dataPoint.Type switch
        {
            WaterfallType.Start => WaterfallColors.Start,
            WaterfallType.Delta => dataPoint.IsPositive ? WaterfallColors.DeltaPositive : WaterfallColors.DeltaNegative,
            WaterfallType.Subtotal => WaterfallColors.Subtotal,
            WaterfallType.Total => WaterfallColors.Total,
            _ => WaterfallColors.Start
        };
    }

    /// <summary>
    /// Formats the value for display.
    /// </summary>
    private static string FormatValue(WaterfallDataPoint dataPoint)
    {
        double value = dataPoint.Value;

        if (dataPoint.Type == WaterfallType.Delta)
        {
            // Show + or - sign for deltas
            return value >= 0 ? $"+{value:N0}" : $"{value:N0}";
        }

        return $"{value:N0}";
    }
}
