using System.Collections.Generic;
using SmartChartAddin.Core.Charts;
using SmartChartAddin.Core.Data.Models;
using SmartChartAddin.Core.Rendering;

namespace SmartChartAddin.Core.Examples;

/// <summary>
/// Example showing how to create a waterfall chart.
/// </summary>
public static class WaterfallChartExample
{
    /// <summary>
    /// Creates a sample EBITDA bridge waterfall chart.
    /// This is a common financial analysis chart showing how revenue
    /// transforms into profit through various adjustments.
    /// </summary>
    /// <param name="renderer">The shape renderer to use.</param>
    public static void CreateEbitdaBridge(IShapeRenderer renderer)
    {
        // Sample financial data
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Revenue", 1000, WaterfallType.Start),
            new("COGS", -400, WaterfallType.Delta),
            new("Gross Profit", 0, WaterfallType.Subtotal),
            new("OpEx", -200, WaterfallType.Delta),
            new("D&A", -50, WaterfallType.Delta),
            new("EBITDA", 0, WaterfallType.Total)
        };

        // Create the chart builder
        var builder = new WaterfallChartBuilder(renderer);

        // Build the chart with custom options
        var options = new WaterfallLayoutOptions
        {
            ChartLeft = 50,
            ChartTop = 100,
            ChartWidth = 650,
            ChartHeight = 400,
            ShowValueLabels = true,
            ShowCategoryLabels = true
        };

        builder.Build(dataPoints, options);
    }

    /// <summary>
    /// Creates a sample quarterly revenue progression chart.
    /// </summary>
    /// <param name="renderer">The shape renderer to use.</param>
    public static void CreateQuarterlyProgression(IShapeRenderer renderer)
    {
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Q1", 250, WaterfallType.Start),
            new("Growth", 30, WaterfallType.Delta),
            new("New Customers", 45, WaterfallType.Delta),
            new("Churn", -15, WaterfallType.Delta),
            new("Q2", 0, WaterfallType.Total)
        };

        var builder = new WaterfallChartBuilder(renderer);
        builder.Build(dataPoints);
    }
}
