using System.Collections.Generic;
using SmartChartAddin.Core.Data.Models;

namespace SmartChartAddin.Core.Charts;

/// <summary>
/// Interface for chart builders.
/// </summary>
public interface IChartBuilder<TDataPoint>
{
    /// <summary>
    /// Builds and renders a chart.
    /// </summary>
    /// <param name="dataPoints">The data points for the chart.</param>
    /// <returns>The identifier for the rendered chart.</returns>
    object? Build(List<TDataPoint> dataPoints);
}
