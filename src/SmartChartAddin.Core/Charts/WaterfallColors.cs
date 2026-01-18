namespace SmartChartAddin.Core.Charts;

/// <summary>
/// Default color palette for waterfall charts.
/// Colors are in RGB hex format.
/// </summary>
public static class WaterfallColors
{
    /// <summary>
    /// Start bar color - Gray (#808080)
    /// </summary>
    public const string Start = "#808080";

    /// <summary>
    /// Positive delta bar color - Green (#4CAF50)
    /// </summary>
    public const string DeltaPositive = "#4CAF50";

    /// <summary>
    /// Negative delta bar color - Red (#F44336)
    /// </summary>
    public const string DeltaNegative = "#F44336";

    /// <summary>
    /// Subtotal bar color - Blue Gray (#607D8B)
    /// </summary>
    public const string Subtotal = "#607D8B";

    /// <summary>
    /// Total bar color - Dark Gray (#424242)
    /// </summary>
    public const string Total = "#424242";

    /// <summary>
    /// Connector line color - Light Gray (#BDBDBD)
    /// </summary>
    public const string Connector = "#BDBDBD";

    /// <summary>
    /// Label text color - Dark (#212121)
    /// </summary>
    public const string LabelText = "#212121";

    /// <summary>
    /// Value text color - White for dark bars (#FFFFFF)
    /// </summary>
    public const string ValueTextLight = "#FFFFFF";

    /// <summary>
    /// Value text color - Dark for light bars (#212121)
    /// </summary>
    public const string ValueTextDark = "#212121";
}
