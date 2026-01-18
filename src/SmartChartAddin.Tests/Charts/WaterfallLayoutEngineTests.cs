using System.Collections.Generic;
using SmartChartAddin.Core.Charts;
using SmartChartAddin.Core.Data.Models;
using Xunit;

namespace SmartChartAddin.Tests.Charts;

public class WaterfallLayoutEngineTests
{
    [Fact]
    public void CalculateLayout_ShouldConvertToPixelCoordinates()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Add", 50, WaterfallType.Delta),
            new("Total", 0, WaterfallType.Total)
        };
        var options = new WaterfallLayoutOptions
        {
            ChartLeft = 100,
            ChartTop = 50,
            ChartWidth = 400,
            ChartHeight = 300,
            BarWidthRatio = 0.6,
            BarSpacing = 20
        };

        // Act
        var layout = WaterfallLayoutEngine.CalculateLayout(dataPoints, options);

        // Assert
        Assert.Equal(3, layout.Bars.Count);
        Assert.Equal(2, layout.Connectors.Count);
    }

    [Fact]
    public void CalculateLayout_BarsShouldBeWithinChartBounds()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("A", 100, WaterfallType.Start),
            new("B", -30, WaterfallType.Delta),
            new("C", 20, WaterfallType.Delta),
            new("D", 0, WaterfallType.Total)
        };
        var options = new WaterfallLayoutOptions
        {
            ChartLeft = 100,
            ChartTop = 50,
            ChartWidth = 400,
            ChartHeight = 300
        };

        // Act
        var layout = WaterfallLayoutEngine.CalculateLayout(dataPoints, options);

        // Assert
        foreach (var bar in layout.Bars)
        {
            Assert.True(bar.X >= options.ChartLeft, $"Bar X ({bar.X}) should be >= ChartLeft ({options.ChartLeft})");
            Assert.True(bar.X + bar.Width <= options.ChartLeft + options.ChartWidth,
                $"Bar right edge should be <= chart right edge");
            Assert.True(bar.Y >= options.ChartTop, $"Bar Y ({bar.Y}) should be >= ChartTop ({options.ChartTop})");
            Assert.True(bar.Y + bar.Height <= options.ChartTop + options.ChartHeight,
                $"Bar bottom should be <= chart bottom");
        }
    }

    [Fact]
    public void CalculateLayout_BarsShouldHaveCorrectColors()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Increase", 30, WaterfallType.Delta),
            new("Decrease", -20, WaterfallType.Delta),
            new("Subtotal", 0, WaterfallType.Subtotal),
            new("Total", 0, WaterfallType.Total)
        };
        var options = WaterfallLayoutOptions.Default;

        // Act
        var layout = WaterfallLayoutEngine.CalculateLayout(dataPoints, options);

        // Assert
        Assert.Equal(WaterfallColors.Start, layout.Bars[0].FillColor);
        Assert.Equal(WaterfallColors.DeltaPositive, layout.Bars[1].FillColor);
        Assert.Equal(WaterfallColors.DeltaNegative, layout.Bars[2].FillColor);
        Assert.Equal(WaterfallColors.Subtotal, layout.Bars[3].FillColor);
        Assert.Equal(WaterfallColors.Total, layout.Bars[4].FillColor);
    }

    [Fact]
    public void CalculateLayout_LabelsShouldBePositionedCorrectly()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Revenue", 100, WaterfallType.Start),
            new("Growth", 50, WaterfallType.Delta)
        };
        var options = WaterfallLayoutOptions.Default;

        // Act
        var layout = WaterfallLayoutEngine.CalculateLayout(dataPoints, options);

        // Assert
        Assert.Equal(2, layout.Labels.Count);
        Assert.Equal("Revenue", layout.Labels[0].Text);
        Assert.Equal("100", layout.Labels[0].ValueText);
        Assert.Equal("Growth", layout.Labels[1].Text);
        Assert.Equal("+50", layout.Labels[1].ValueText);  // Positive delta shows + sign
    }

    [Fact]
    public void CalculateLayout_NegativeDelta_ShouldShowMinusSign()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Loss", -25, WaterfallType.Delta)
        };
        var options = WaterfallLayoutOptions.Default;

        // Act
        var layout = WaterfallLayoutEngine.CalculateLayout(dataPoints, options);

        // Assert
        Assert.Equal("-25", layout.Labels[1].ValueText);
    }
}
