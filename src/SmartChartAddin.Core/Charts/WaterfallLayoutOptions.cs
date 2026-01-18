namespace SmartChartAddin.Core.Charts;

/// <summary>
/// Options for waterfall chart layout calculation.
/// </summary>
public class WaterfallLayoutOptions
{
    /// <summary>
    /// Left position of the chart area in points.
    /// </summary>
    public double ChartLeft { get; set; } = 50;

    /// <summary>
    /// Top position of the chart area in points.
    /// </summary>
    public double ChartTop { get; set; } = 100;

    /// <summary>
    /// Width of the chart area in points.
    /// </summary>
    public double ChartWidth { get; set; } = 600;

    /// <summary>
    /// Height of the chart area in points.
    /// </summary>
    public double ChartHeight { get; set; } = 350;

    /// <summary>
    /// Ratio of bar width to total available width per bar (0.0 to 1.0).
    /// </summary>
    public double BarWidthRatio { get; set; } = 0.7;

    /// <summary>
    /// Spacing between bars in points.
    /// </summary>
    public double BarSpacing { get; set; } = 10;

    /// <summary>
    /// Padding at the top and bottom of the chart for labels.
    /// </summary>
    public double VerticalPadding { get; set; } = 30;

    /// <summary>
    /// Height of category labels area at the bottom.
    /// </summary>
    public double LabelAreaHeight { get; set; } = 40;

    /// <summary>
    /// Whether to show value labels on bars.
    /// </summary>
    public bool ShowValueLabels { get; set; } = true;

    /// <summary>
    /// Whether to show category labels below bars.
    /// </summary>
    public bool ShowCategoryLabels { get; set; } = true;

    /// <summary>
    /// Default layout options.
    /// </summary>
    public static WaterfallLayoutOptions Default => new WaterfallLayoutOptions();
}
