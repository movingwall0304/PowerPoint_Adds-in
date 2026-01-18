using System.Collections.Generic;
using SmartChartAddin.Core.Data.Models;
using SmartChartAddin.Core.Rendering;

namespace SmartChartAddin.Core.Charts;

/// <summary>
/// Builds and renders a waterfall chart using the provided shape renderer.
/// </summary>
public class WaterfallChartBuilder
{
    private readonly IShapeRenderer _renderer;

    /// <summary>
    /// Creates a new WaterfallChartBuilder with the specified renderer.
    /// </summary>
    /// <param name="renderer">The shape renderer to use for drawing.</param>
    public WaterfallChartBuilder(IShapeRenderer renderer)
    {
        _renderer = renderer;
    }

    /// <summary>
    /// Builds and renders a waterfall chart.
    /// </summary>
    /// <param name="dataPoints">The data points for the chart.</param>
    /// <param name="options">Layout options (optional, uses defaults if null).</param>
    /// <returns>The group identifier for the complete chart.</returns>
    public object? Build(List<WaterfallDataPoint> dataPoints, WaterfallLayoutOptions? options = null)
    {
        if (dataPoints == null || dataPoints.Count == 0)
        {
            return null;
        }

        options ??= WaterfallLayoutOptions.Default;

        // Calculate layout
        var layout = WaterfallLayoutEngine.CalculateLayout(dataPoints, options);

        if (layout.Bars.Count == 0)
        {
            return null;
        }

        _renderer.BeginDraw();

        var shapeIds = new List<object>();

        try
        {
            // Draw bars
            foreach (var bar in layout.Bars)
            {
                var barId = _renderer.DrawRectangle(
                    bar.X, bar.Y, bar.Width, bar.Height,
                    bar.FillColor,
                    null, 0);
                shapeIds.Add(barId);
            }

            // Draw connector lines
            foreach (var connector in layout.Connectors)
            {
                var lineId = _renderer.DrawLine(
                    connector.X1, connector.Y1,
                    connector.X2, connector.Y2,
                    connector.Color,
                    connector.LineWidth,
                    connector.IsDashed);
                shapeIds.Add(lineId);
            }

            // Draw labels
            foreach (var label in layout.Labels)
            {
                if (label.IsValueLabel && options.ShowValueLabels)
                {
                    var textId = _renderer.DrawText(
                        label.ValueText,
                        label.X, label.Y,
                        label.Color,
                        fontSize: 10,
                        isBold: true,
                        horizontalAlignment: ConvertAlignment(label.HorizontalAlignment),
                        verticalAlignment: ConvertAlignment(label.VerticalAlignment));
                    shapeIds.Add(textId);
                }
                else if (!label.IsValueLabel && options.ShowCategoryLabels)
                {
                    var textId = _renderer.DrawText(
                        label.Text,
                        label.X, label.Y,
                        label.Color,
                        fontSize: 9,
                        isBold: false,
                        horizontalAlignment: ConvertAlignment(label.HorizontalAlignment),
                        verticalAlignment: ConvertAlignment(label.VerticalAlignment));
                    shapeIds.Add(textId);
                }
            }

            // Group all shapes
            var groupId = _renderer.GroupShapes(shapeIds.ToArray());

            return groupId;
        }
        finally
        {
            _renderer.EndDraw();
        }
    }

    /// <summary>
    /// Converts TextAlignment to TextAlign.
    /// </summary>
    private static TextAlign ConvertAlignment(TextAlignment alignment)
    {
        return alignment switch
        {
            TextAlignment.Left => TextAlign.Left,
            TextAlignment.Center => TextAlign.Center,
            TextAlignment.Right => TextAlign.Right,
            TextAlignment.Top => TextAlign.Top,
            TextAlignment.Middle => TextAlign.Middle,
            TextAlignment.Bottom => TextAlign.Bottom,
            _ => TextAlign.Center
        };
    }
}
