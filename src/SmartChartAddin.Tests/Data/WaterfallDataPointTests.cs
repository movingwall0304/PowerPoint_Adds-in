using System;
using SmartChartAddin.Core.Data.Models;
using Xunit;

namespace SmartChartAddin.Tests.Data;

public class WaterfallDataPointTests
{
    [Fact]
    public void Create_StartPoint_ShouldHaveCorrectProperties()
    {
        // Arrange & Act
        var point = new WaterfallDataPoint("Revenue", 100, WaterfallType.Start);

        // Assert
        Assert.Equal("Revenue", point.Label);
        Assert.Equal(100, point.Value);
        Assert.Equal(WaterfallType.Start, point.Type);
    }

    [Fact]
    public void Create_PositiveDelta_ShouldHavePositiveValue()
    {
        // Arrange & Act
        var point = new WaterfallDataPoint("Sales", 30, WaterfallType.Delta);

        // Assert
        Assert.Equal(30, point.Value);
        Assert.True(point.IsPositive);
    }

    [Fact]
    public void Create_NegativeDelta_ShouldHaveNegativeValue()
    {
        // Arrange & Act
        var point = new WaterfallDataPoint("Costs", -20, WaterfallType.Delta);

        // Assert
        Assert.Equal(-20, point.Value);
        Assert.False(point.IsPositive);
    }

    [Fact]
    public void Create_Subtotal_ShouldBeMarkedAsCalculated()
    {
        // Arrange & Act
        var point = new WaterfallDataPoint("Subtotal", 0, WaterfallType.Subtotal);

        // Assert
        Assert.True(point.IsCalculated);
    }

    [Fact]
    public void Create_Total_ShouldBeMarkedAsCalculated()
    {
        // Arrange & Act
        var point = new WaterfallDataPoint("Total", 0, WaterfallType.Total);

        // Assert
        Assert.True(point.IsCalculated);
    }

    [Fact]
    public void Create_Delta_ShouldNotBeMarkedAsCalculated()
    {
        // Arrange & Act
        var point = new WaterfallDataPoint("Sales", 30, WaterfallType.Delta);

        // Assert
        Assert.False(point.IsCalculated);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidLabel_ShouldThrowArgumentException(string? invalidLabel)
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new WaterfallDataPoint(invalidLabel!, 100, WaterfallType.Start));
    }
}
