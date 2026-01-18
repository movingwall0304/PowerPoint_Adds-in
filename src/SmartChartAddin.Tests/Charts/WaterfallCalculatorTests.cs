using System.Collections.Generic;
using SmartChartAddin.Core.Charts;
using SmartChartAddin.Core.Data.Models;
using Xunit;

namespace SmartChartAddin.Tests.Charts;

public class WaterfallCalculatorTests
{
    [Fact]
    public void CalculateRunningTotals_SimpleSequence_ShouldCalculateCorrectly()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Revenue", 100, WaterfallType.Start),
            new("Sales", 30, WaterfallType.Delta),
            new("Costs", -20, WaterfallType.Delta),
            new("Total", 0, WaterfallType.Total)
        };

        // Act
        var result = WaterfallCalculator.CalculateRunningTotals(dataPoints);

        // Assert
        Assert.Equal(4, result.Count);
        Assert.Equal(100, result[0].RunningTotal);  // Start: 100
        Assert.Equal(130, result[1].RunningTotal);  // 100 + 30 = 130
        Assert.Equal(110, result[2].RunningTotal);  // 130 - 20 = 110
        Assert.Equal(110, result[3].RunningTotal);  // Total: 110
    }

    [Fact]
    public void CalculateRunningTotals_WithSubtotal_ShouldResetAndContinue()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Q1 Revenue", 100, WaterfallType.Start),
            new("Q1 Growth", 20, WaterfallType.Delta),
            new("Q1 Total", 0, WaterfallType.Subtotal),
            new("Q2 Growth", 15, WaterfallType.Delta),
            new("Q2 Total", 0, WaterfallType.Total)
        };

        // Act
        var result = WaterfallCalculator.CalculateRunningTotals(dataPoints);

        // Assert
        Assert.Equal(100, result[0].RunningTotal);  // Start: 100
        Assert.Equal(120, result[1].RunningTotal);  // 100 + 20 = 120
        Assert.Equal(120, result[2].RunningTotal);  // Subtotal: 120
        Assert.Equal(135, result[3].RunningTotal);  // 120 + 15 = 135
        Assert.Equal(135, result[4].RunningTotal);  // Total: 135
    }

    [Fact]
    public void CalculateRunningTotals_ShouldUpdateSubtotalAndTotalValues()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Add", 50, WaterfallType.Delta),
            new("Subtotal", 0, WaterfallType.Subtotal),  // Should become 150
            new("Remove", -30, WaterfallType.Delta),
            new("Total", 0, WaterfallType.Total)  // Should become 120
        };

        // Act
        var result = WaterfallCalculator.CalculateRunningTotals(dataPoints);

        // Assert
        Assert.Equal(150, result[2].DataPoint.Value);  // Subtotal updated to 150
        Assert.Equal(120, result[4].DataPoint.Value);  // Total updated to 120
    }

    [Fact]
    public void CalculateBarPositions_ShouldCalculateCorrectYPositions()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Add", 30, WaterfallType.Delta),
            new("Remove", -20, WaterfallType.Delta),
            new("Total", 0, WaterfallType.Total)
        };
        var calculated = WaterfallCalculator.CalculateRunningTotals(dataPoints);

        // Act
        var positions = WaterfallCalculator.CalculateBarPositions(calculated);

        // Assert
        // Start bar: from 0 to 100
        Assert.Equal(0, positions[0].BottomY);
        Assert.Equal(100, positions[0].TopY);

        // Add bar: from 100 to 130 (floating)
        Assert.Equal(100, positions[1].BottomY);
        Assert.Equal(130, positions[1].TopY);

        // Remove bar: from 130 to 110 (going down)
        Assert.Equal(110, positions[2].BottomY);
        Assert.Equal(130, positions[2].TopY);

        // Total bar: from 0 to 110
        Assert.Equal(0, positions[3].BottomY);
        Assert.Equal(110, positions[3].TopY);
    }

    [Fact]
    public void CalculateConnectorLines_ShouldConnectBars()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>
        {
            new("Start", 100, WaterfallType.Start),
            new("Add", 30, WaterfallType.Delta),
            new("Total", 0, WaterfallType.Total)
        };
        var calculated = WaterfallCalculator.CalculateRunningTotals(dataPoints);
        var positions = WaterfallCalculator.CalculateBarPositions(calculated);

        // Act
        var connectors = WaterfallCalculator.CalculateConnectorLines(positions);

        // Assert
        // Connector from Start to Add (at height 100)
        Assert.Equal(100, connectors[0].Y);

        // Connector from Add to Total (at height 130)
        Assert.Equal(130, connectors[1].Y);
    }

    [Fact]
    public void EmptyDataPoints_ShouldReturnEmptyResult()
    {
        // Arrange
        var dataPoints = new List<WaterfallDataPoint>();

        // Act
        var result = WaterfallCalculator.CalculateRunningTotals(dataPoints);

        // Assert
        Assert.Empty(result);
    }
}
