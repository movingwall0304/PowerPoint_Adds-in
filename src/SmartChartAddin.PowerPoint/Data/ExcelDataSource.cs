using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SmartChartAddin.Core.Data;
using SmartChartAddin.Core.Data.Models;
using Excel = Microsoft.Office.Interop.Excel;

namespace SmartChartAddin.PowerPoint.Data;

/// <summary>
/// Reads waterfall chart data from an Excel range.
/// Expected format:
/// Column A: Label (string)
/// Column B: Value (number)
/// Column C: Type (Start/Delta/Subtotal/Total) - optional, defaults to Delta
/// </summary>
public class ExcelDataSource : IWaterfallDataSource, IDisposable
{
    private Excel.Application? _excelApp;
    private Excel.Workbook? _workbook;
    private Excel.Range? _dataRange;
    private readonly string _filePath;
    private readonly string _rangeName;
    private List<WaterfallDataPoint>? _cachedData;

    /// <summary>
    /// Creates a new ExcelDataSource.
    /// </summary>
    /// <param name="filePath">Path to the Excel file.</param>
    /// <param name="rangeName">Named range or cell range (e.g., "A1:C10" or "WaterfallData").</param>
    public ExcelDataSource(string filePath, string rangeName)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        _rangeName = rangeName ?? throw new ArgumentNullException(nameof(rangeName));
    }

    /// <summary>
    /// Creates a new ExcelDataSource from an existing Excel range.
    /// </summary>
    /// <param name="range">The Excel range containing the data.</param>
    public ExcelDataSource(Excel.Range range)
    {
        _dataRange = range ?? throw new ArgumentNullException(nameof(range));
        _excelApp = range.Application;
        _workbook = range.Worksheet.Parent as Excel.Workbook;
        _filePath = _workbook?.FullName ?? "Unknown";
        _rangeName = range.Address;
    }

    /// <inheritdoc />
    public bool IsConnected => _dataRange != null || !string.IsNullOrEmpty(_filePath);

    /// <inheritdoc />
    public string SourceId => $"{_filePath}!{_rangeName}";

    /// <inheritdoc />
    public List<WaterfallDataPoint> ReadData()
    {
        if (_cachedData != null)
            return _cachedData;

        EnsureConnected();

        var dataPoints = new List<WaterfallDataPoint>();

        try
        {
            var range = _dataRange!;
            int rowCount = range.Rows.Count;
            int colCount = range.Columns.Count;

            object[,]? values = null;

            if (rowCount == 1 && colCount == 1)
            {
                // Single cell
                values = new object[2, 4];
                values[1, 1] = range.Value;
            }
            else
            {
                values = range.Value as object[,];
            }

            if (values == null)
                return dataPoints;

            // Iterate through rows (1-indexed in Excel)
            for (int row = 1; row <= values.GetLength(0); row++)
            {
                // Skip header row if present
                if (row == 1 && IsHeaderRow(values, row))
                    continue;

                var label = values[row, 1]?.ToString();
                if (string.IsNullOrWhiteSpace(label))
                    continue;

                double value = 0;
                if (colCount >= 2 && values[row, 2] != null)
                {
                    double.TryParse(values[row, 2].ToString(), out value);
                }

                var type = WaterfallType.Delta;
                if (colCount >= 3 && values[row, 3] != null)
                {
                    type = ParseType(values[row, 3].ToString());
                }

                dataPoints.Add(new WaterfallDataPoint(label, value, type));
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error reading Excel data: {ex.Message}");
            throw;
        }

        _cachedData = dataPoints;
        return dataPoints;
    }

    /// <inheritdoc />
    public void Refresh()
    {
        _cachedData = null;
    }

    /// <summary>
    /// Opens the Excel file and connects to the specified range.
    /// </summary>
    public void Connect()
    {
        if (_dataRange != null)
            return;

        _excelApp = new Excel.Application
        {
            Visible = false,
            DisplayAlerts = false
        };

        try
        {
            _workbook = _excelApp.Workbooks.Open(_filePath, ReadOnly: true);

            // Try to find the range
            try
            {
                // First try as named range
                _dataRange = _workbook.Names.Item(_rangeName).RefersToRange;
            }
            catch
            {
                // Try as cell address (e.g., "Sheet1!A1:C10" or "A1:C10")
                var sheet = _workbook.ActiveSheet as Excel.Worksheet;
                if (sheet != null)
                {
                    _dataRange = sheet.Range[_rangeName];
                }
            }

            if (_dataRange == null)
            {
                throw new InvalidOperationException($"Could not find range: {_rangeName}");
            }
        }
        catch
        {
            Disconnect();
            throw;
        }
    }

    /// <summary>
    /// Closes the Excel connection.
    /// </summary>
    public void Disconnect()
    {
        if (_dataRange != null)
        {
            Marshal.ReleaseComObject(_dataRange);
            _dataRange = null;
        }

        if (_workbook != null)
        {
            _workbook.Close(SaveChanges: false);
            Marshal.ReleaseComObject(_workbook);
            _workbook = null;
        }

        if (_excelApp != null)
        {
            _excelApp.Quit();
            Marshal.ReleaseComObject(_excelApp);
            _excelApp = null;
        }

        _cachedData = null;
    }

    private void EnsureConnected()
    {
        if (_dataRange == null)
        {
            Connect();
        }
    }

    private static bool IsHeaderRow(object[,] values, int row)
    {
        var firstCell = values[row, 1]?.ToString()?.ToLowerInvariant();
        return firstCell == "label" || firstCell == "name" || firstCell == "category";
    }

    private static WaterfallType ParseType(string? typeStr)
    {
        if (string.IsNullOrWhiteSpace(typeStr))
            return WaterfallType.Delta;

        return typeStr.ToLowerInvariant() switch
        {
            "start" or "initial" or "begin" => WaterfallType.Start,
            "subtotal" or "sub" => WaterfallType.Subtotal,
            "total" or "end" or "final" => WaterfallType.Total,
            _ => WaterfallType.Delta
        };
    }

    public void Dispose()
    {
        Disconnect();
        GC.SuppressFinalize(this);
    }
}
