using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SmartChartAddin.Core.Data.Models;

namespace SmartChartAddin.Core.Data;

/// <summary>
/// Reads waterfall chart data from a JSON file or string.
/// </summary>
public class JsonDataSource : IWaterfallDataSource
{
    private readonly string _source;
    private readonly bool _isFilePath;
    private List<WaterfallDataPoint>? _cachedData;

    /// <summary>
    /// Creates a new JsonDataSource from a file path.
    /// </summary>
    /// <param name="filePath">Path to the JSON file.</param>
    public static JsonDataSource FromFile(string filePath)
    {
        return new JsonDataSource(filePath, isFilePath: true);
    }

    /// <summary>
    /// Creates a new JsonDataSource from a JSON string.
    /// </summary>
    /// <param name="jsonString">JSON string containing the data.</param>
    public static JsonDataSource FromString(string jsonString)
    {
        return new JsonDataSource(jsonString, isFilePath: false);
    }

    private JsonDataSource(string source, bool isFilePath)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
        _isFilePath = isFilePath;
    }

    /// <inheritdoc />
    public bool IsConnected => true;

    /// <inheritdoc />
    public string SourceId => _isFilePath ? _source : "JSON String";

    /// <inheritdoc />
    public List<WaterfallDataPoint> ReadData()
    {
        if (_cachedData != null)
            return _cachedData;

        string json = _isFilePath ? File.ReadAllText(_source) : _source;

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var dataContainer = JsonSerializer.Deserialize<WaterfallDataContainer>(json, options);

        if (dataContainer?.Data == null)
        {
            // Try deserializing as array directly
            var items = JsonSerializer.Deserialize<List<WaterfallJsonItem>>(json, options);
            if (items != null)
            {
                _cachedData = ConvertToDataPoints(items);
                return _cachedData;
            }

            return new List<WaterfallDataPoint>();
        }

        _cachedData = ConvertToDataPoints(dataContainer.Data);
        return _cachedData;
    }

    /// <inheritdoc />
    public void Refresh()
    {
        _cachedData = null;
    }

    private List<WaterfallDataPoint> ConvertToDataPoints(List<WaterfallJsonItem> items)
    {
        var result = new List<WaterfallDataPoint>();

        foreach (var item in items)
        {
            if (string.IsNullOrWhiteSpace(item.Label))
                continue;

            var type = ParseType(item.Type);
            result.Add(new WaterfallDataPoint(item.Label, item.Value, type));
        }

        return result;
    }

    private static WaterfallType ParseType(string? typeStr)
    {
        if (string.IsNullOrWhiteSpace(typeStr))
            return WaterfallType.Delta;

        return typeStr.ToLowerInvariant() switch
        {
            "start" => WaterfallType.Start,
            "subtotal" => WaterfallType.Subtotal,
            "total" => WaterfallType.Total,
            _ => WaterfallType.Delta
        };
    }

    /// <summary>
    /// Container for waterfall data in JSON format.
    /// </summary>
    private class WaterfallDataContainer
    {
        public List<WaterfallJsonItem>? Data { get; set; }
        public WaterfallChartOptions? Options { get; set; }
    }

    /// <summary>
    /// A single data item in JSON format.
    /// </summary>
    private class WaterfallJsonItem
    {
        public string Label { get; set; } = string.Empty;
        public double Value { get; set; }
        public string? Type { get; set; }
    }

    /// <summary>
    /// Optional chart options from JSON.
    /// </summary>
    private class WaterfallChartOptions
    {
        public string? Title { get; set; }
        public bool ShowValues { get; set; } = true;
        public bool ShowLabels { get; set; } = true;
    }
}
