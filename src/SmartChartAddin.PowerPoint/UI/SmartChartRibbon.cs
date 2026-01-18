using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Office.Core;
using SmartChartAddin.Core.Charts;
using SmartChartAddin.Core.Data.Models;
using SmartChartAddin.PowerPoint.Rendering;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace SmartChartAddin.PowerPoint.UI;

/// <summary>
/// Ribbon callbacks for the Smart Chart Add-in.
/// </summary>
[ComVisible(true)]
public class SmartChartRibbon : IRibbonExtensibility
{
    private IRibbonUI? _ribbon;
    private readonly PowerPoint.Application _application;

    public SmartChartRibbon(PowerPoint.Application application)
    {
        _application = application;
    }

    #region IRibbonExtensibility

    public string GetCustomUI(string ribbonID)
    {
        return GetResourceText("SmartChartAddin.PowerPoint.UI.SmartChartRibbon.xml");
    }

    #endregion

    #region Ribbon Callbacks

    public void Ribbon_Load(IRibbonUI ribbonUI)
    {
        _ribbon = ribbonUI;
    }

    /// <summary>
    /// Inserts a waterfall chart on the current slide.
    /// </summary>
    public void OnInsertWaterfallChart(IRibbonControl control)
    {
        try
        {
            // Get sample data (in real use, this would come from a dialog or Excel)
            var dataPoints = GetSampleWaterfallData();

            // Create renderer
            var renderer = new PowerPointShapeRenderer(_application);

            // Create chart builder
            var builder = new WaterfallChartBuilder(renderer);

            // Configure options
            var options = new WaterfallLayoutOptions
            {
                ChartLeft = 50,
                ChartTop = 100,
                ChartWidth = 620,
                ChartHeight = 380,
                ShowValueLabels = true,
                ShowCategoryLabels = true
            };

            // Build the chart
            builder.Build(dataPoints, options);

            MessageBox.Show("Waterfall chart inserted successfully!",
                "Smart Chart",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error inserting chart: {ex.Message}",
                "Smart Chart Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Gets sample waterfall data for demonstration.
    /// </summary>
    private List<WaterfallDataPoint> GetSampleWaterfallData()
    {
        return new List<WaterfallDataPoint>
        {
            new("Revenue", 1000, WaterfallType.Start),
            new("Product Sales", 250, WaterfallType.Delta),
            new("Services", 150, WaterfallType.Delta),
            new("COGS", -400, WaterfallType.Delta),
            new("Gross Profit", 0, WaterfallType.Subtotal),
            new("Marketing", -120, WaterfallType.Delta),
            new("R&D", -80, WaterfallType.Delta),
            new("Admin", -50, WaterfallType.Delta),
            new("EBITDA", 0, WaterfallType.Total)
        };
    }

    public void OnInsertMekkoChart(IRibbonControl control)
    {
        MessageBox.Show("Mekko chart coming soon!",
            "Smart Chart",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public void OnInsertGanttChart(IRibbonControl control)
    {
        MessageBox.Show("Gantt chart coming soon!",
            "Smart Chart",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public void OnLinkExcelData(IRibbonControl control)
    {
        MessageBox.Show("Excel data linking coming soon!",
            "Smart Chart",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public void OnEditChartData(IRibbonControl control)
    {
        MessageBox.Show("Chart data editing coming soon!",
            "Smart Chart",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public void OnRefreshData(IRibbonControl control)
    {
        MessageBox.Show("Data refresh coming soon!",
            "Smart Chart",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public void OnChartStyles(IRibbonControl control)
    {
        MessageBox.Show("Chart styles coming soon!",
            "Smart Chart",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public void OnChartColors(IRibbonControl control)
    {
        MessageBox.Show("Chart colors coming soon!",
            "Smart Chart",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    #endregion

    #region Helpers

    private static string GetResourceText(string resourceName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            // Fallback: try to read from file
            var xmlPath = Path.Combine(
                Path.GetDirectoryName(assembly.Location) ?? "",
                "UI",
                "SmartChartRibbon.xml");

            if (File.Exists(xmlPath))
            {
                return File.ReadAllText(xmlPath);
            }

            throw new InvalidOperationException($"Resource not found: {resourceName}");
        }

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    #endregion
}
