using System.Collections.Generic;
using Moq;
using SmartChartAddin.Core.Charts;
using SmartChartAddin.Core.Data.Models;
using SmartChartAddin.Core.Rendering;
using Xunit;

namespace SmartChartAddin.Tests.Charts;

public class WaterfallChartBuilderTests
{
    private readonly Mock<IShapeRenderer> _mockRenderer;
    private readonly WaterfallChartBuilder _builder;

    public WaterfallChartBuilderTests()
    {
        _mockRenderer = new Mock<IShapeRenderer>();
        _mockRenderer.Setup(r => r.DrawRectangle(
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<double>()))
            .Returns((object)"rect");
        _mockRenderer.Setup(r => r.DrawLine(
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<string>(), It.IsAny<double>(), It.IsAny<bool>()))
            .Returns((object)"line");
        _mockRenderer.Setup(r => r.DrawText(
            It.IsAny<string>(),
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<string>(), It.IsAny<double>(), It.IsAny<bool>(),
            It.IsAny<TextAlign>(), It.IsAny<TextAlign>()))
            .Returns((object)"text");

        _builder = new WaterfallChartBuilder(_mockRenderer.Object);
    }

    [Fact]
    public void Build_ShouldCallBeginAndEndDraw()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Total", 0, WaterfallType.Total)
        };

        // Act
        _builder.Build(dataPoints);

        // Assert
        _mockRenderer.Verify(r => r.BeginDraw(), Times.Once);
        _mockRenderer.Verify(r => r.EndDraw(), Times.Once);
    }

    [Fact]
    public void Build_ShouldDrawBarsForEachDataPoint()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Add", 50, WaterfallType.Delta),
            new("Total", 0, WaterfallType.Total)
        };

        // Act
        _builder.Build(dataPoints);

        // Assert - Should draw 3 rectangles (one for each bar)
        _mockRenderer.Verify(r => r.DrawRectangle(
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<double>()),
            Times.Exactly(3));
    }

    [Fact]
    public void Build_ShouldDrawConnectorLines()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Add", 50, WaterfallType.Delta),
            new("Total", 0, WaterfallType.Total)
        };

        // Act
        _builder.Build(dataPoints);

        // Assert - Should draw 2 connector lines (between 3 bars)
        _mockRenderer.Verify(r => r.DrawLine(
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<double>(), It.IsAny<double>(),
            WaterfallColors.Connector,
            It.IsAny<double>(), true),
            Times.Exactly(2));
    }

    [Fact]
    public void Build_ShouldDrawValueLabels()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Revenue", 100, WaterfallType.Start),
            new("Growth", 50, WaterfallType.Delta)
        };
        var options = new WaterfallLayoutOptions { ShowValueLabels = true };

        // Act
        _builder.Build(dataPoints, options);

        // Assert - Should draw text for value labels
        _mockRenderer.Verify(r => r.DrawText(
            It.IsAny<string>(),
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<string>(), It.IsAny<double>(), It.IsAny<bool>(),
            It.IsAny<TextAlign>(), It.IsAny<TextAlign>()),
            Times.AtLeast(2));
    }

    [Fact]
    public void Build_WithPositiveDelta_ShouldUseGreenColor()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Increase", 30, WaterfallType.Delta)
        };

        // Act
        _builder.Build(dataPoints);

        // Assert
        _mockRenderer.Verify(r => r.DrawRectangle(
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<double>(), It.IsAny<double>(),
            WaterfallColors.DeltaPositive,
            It.IsAny<string?>(), It.IsAny<double>()),
            Times.Once);
    }

    [Fact]
    public void Build_WithNegativeDelta_ShouldUseRedColor()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Decrease", -30, WaterfallType.Delta)
        };

        // Act
        _builder.Build(dataPoints);

        // Assert
        _mockRenderer.Verify(r => r.DrawRectangle(
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<double>(), It.IsAny<double>(),
            WaterfallColors.DeltaNegative,
            It.IsAny<string?>(), It.IsAny<double>()),
            Times.Once);
    }

    [Fact]
    public void Build_ShouldGroupAllShapes()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Total", 0, WaterfallType.Total)
        };

        // Act
        _builder.Build(dataPoints);

        // Assert
        _mockRenderer.Verify(r => r.GroupShapes(It.IsAny<object[]>()), Times.Once);
    }

    [Fact]
    public void Build_EmptyDataPoints_ShouldNotDraw()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>();

        // Act
        _builder.Build(dataPoints);

        // Assert
        _mockRenderer.Verify(r => r.DrawRectangle(
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<double>(), It.IsAny<double>(),
            It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<double>()),
            Times.Never);
    }
}
