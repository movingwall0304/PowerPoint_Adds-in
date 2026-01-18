using System.Collections.Generic;
using SmartChartAddin.Core.Data.Models;

namespace SmartChartAddin.Core.Data;

/// <summary>
/// Interface for data sources that provide waterfall chart data.
/// </summary>
public interface IWaterfallDataSource
{
    /// <summary>
    /// Reads waterfall data points from the source.
    /// </summary>
    /// <returns>List of waterfall data points.</returns>
    List<WaterfallDataPoint> ReadData();

    /// <summary>
    /// Gets whether the data source is connected and ready.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Gets the source identifier (e.g., file path, range address).
    /// </summary>
    string SourceId { get; }

    /// <summary>
    /// Refreshes data from the source.
    /// </summary>
    void Refresh();
}
