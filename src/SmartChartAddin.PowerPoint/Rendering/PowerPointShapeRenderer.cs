using System;
using System.Collections.Generic;
using System.Drawing;
using Microsoft.Office.Core;
using Microsoft.Office.Interop.PowerPoint;
using SmartChartAddin.Core.Rendering;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace SmartChartAddin.PowerPoint.Rendering;

/// <summary>
/// Renders shapes to a PowerPoint slide using the PowerPoint COM API.
/// </summary>
public class PowerPointShapeRenderer : IShapeRenderer
{
    private readonly PowerPoint.Application _application;
    private PowerPoint.Slide? _activeSlide;
    private readonly List<PowerPoint.Shape> _createdShapes = new();

    /// <summary>
    /// Creates a new PowerPointShapeRenderer.
    /// </summary>
    /// <param name="application">The PowerPoint application instance.</param>
    public PowerPointShapeRenderer(PowerPoint.Application application)
    {
        _application = application ?? throw new ArgumentNullException(nameof(application));
    }

    /// <summary>
    /// Creates a renderer for the specified slide.
    /// </summary>
    /// <param name="slide">The target slide.</param>
    public PowerPointShapeRenderer(PowerPoint.Slide slide)
    {
        _activeSlide = slide ?? throw new ArgumentNullException(nameof(slide));
        _application = slide.Application;
    }

    /// <inheritdoc />
    public void BeginDraw()
    {
        _createdShapes.Clear();

        // If no slide specified, use the active slide
        if (_activeSlide == null)
        {
            var activeWindow = _application.ActiveWindow;
            if (activeWindow?.View?.Slide is PowerPoint.Slide slide)
            {
                _activeSlide = slide;
            }
            else
            {
                throw new InvalidOperationException("No active slide found. Please select a slide first.");
            }
        }
    }

    /// <inheritdoc />
    public void EndDraw()
    {
        // Nothing to clean up - shapes are already on the slide
    }

    /// <inheritdoc />
    public object DrawRectangle(
        double x, double y, double width, double height,
        string fillColor,
        string? borderColor = null,
        double borderWidth = 0)
    {
        EnsureActiveSlide();

        var shape = _activeSlide!.Shapes.AddShape(
            MsoAutoShapeType.msoShapeRectangle,
            (float)x,
            (float)y,
            (float)width,
            (float)height);

        // Set fill color
        shape.Fill.Solid();
        shape.Fill.ForeColor.RGB = HexToRgb(fillColor);

        // Set border
        if (!string.IsNullOrEmpty(borderColor) && borderWidth > 0)
        {
            shape.Line.Visible = MsoTriState.msoTrue;
            shape.Line.ForeColor.RGB = HexToRgb(borderColor);
            shape.Line.Weight = (float)borderWidth;
        }
        else
        {
            shape.Line.Visible = MsoTriState.msoFalse;
        }

        _createdShapes.Add(shape);
        return shape;
    }

    /// <inheritdoc />
    public object DrawLine(
        double x1, double y1, double x2, double y2,
        string color,
        double width = 1,
        bool isDashed = false)
    {
        EnsureActiveSlide();

        var shape = _activeSlide!.Shapes.AddLine(
            (float)x1,
            (float)y1,
            (float)x2,
            (float)y2);

        shape.Line.ForeColor.RGB = HexToRgb(color);
        shape.Line.Weight = (float)width;

        if (isDashed)
        {
            shape.Line.DashStyle = MsoLineDashStyle.msoLineDash;
        }

        _createdShapes.Add(shape);
        return shape;
    }

    /// <inheritdoc />
    public object DrawText(
        string text,
        double x, double y,
        string color,
        double fontSize = 11,
        bool isBold = false,
        TextAlign horizontalAlignment = TextAlign.Center,
        TextAlign verticalAlignment = TextAlign.Middle)
    {
        EnsureActiveSlide();

        // Create a text box
        // We need to estimate size - using a reasonable default
        float textWidth = (float)(text.Length * fontSize * 0.6);
        float textHeight = (float)(fontSize * 1.5);

        // Adjust position based on alignment
        float adjustedX = (float)x;
        float adjustedY = (float)y;

        if (horizontalAlignment == TextAlign.Center)
            adjustedX -= textWidth / 2;
        else if (horizontalAlignment == TextAlign.Right)
            adjustedX -= textWidth;

        if (verticalAlignment == TextAlign.Middle)
            adjustedY -= textHeight / 2;
        else if (verticalAlignment == TextAlign.Bottom)
            adjustedY -= textHeight;

        var shape = _activeSlide!.Shapes.AddTextbox(
            MsoTextOrientation.msoTextOrientationHorizontal,
            adjustedX,
            adjustedY,
            textWidth,
            textHeight);

        var textFrame = shape.TextFrame;
        var textRange = textFrame.TextRange;

        textRange.Text = text;
        textRange.Font.Size = (float)fontSize;
        textRange.Font.Bold = isBold ? MsoTriState.msoTrue : MsoTriState.msoFalse;
        textRange.Font.Color.RGB = HexToRgb(color);

        // Set paragraph alignment
        textRange.ParagraphFormat.Alignment = horizontalAlignment switch
        {
            TextAlign.Left => PpParagraphAlignment.ppAlignLeft,
            TextAlign.Right => PpParagraphAlignment.ppAlignRight,
            _ => PpParagraphAlignment.ppAlignCenter
        };

        // Remove background and border
        shape.Fill.Visible = MsoTriState.msoFalse;
        shape.Line.Visible = MsoTriState.msoFalse;

        // Auto-fit text
        textFrame.AutoSize = PpAutoSize.ppAutoSizeShapeToFitText;

        _createdShapes.Add(shape);
        return shape;
    }

    /// <inheritdoc />
    public object GroupShapes(params object[] shapeIds)
    {
        if (shapeIds == null || shapeIds.Length == 0)
            return null!;

        EnsureActiveSlide();

        // Build array of shape names for grouping
        var shapeNames = new List<string>();
        foreach (var shapeId in shapeIds)
        {
            if (shapeId is PowerPoint.Shape shape)
            {
                shapeNames.Add(shape.Name);
            }
        }

        if (shapeNames.Count < 2)
        {
            // Can't group less than 2 shapes
            return shapeIds.Length > 0 ? shapeIds[0] : null!;
        }

        // Create a ShapeRange and group
        var shapeRange = _activeSlide!.Shapes.Range(shapeNames.ToArray());
        var group = shapeRange.Group();

        return group;
    }

    /// <summary>
    /// Converts a hex color string to RGB integer for PowerPoint.
    /// </summary>
    /// <param name="hex">Hex color string (e.g., "#4CAF50" or "4CAF50").</param>
    /// <returns>RGB integer value.</returns>
    private static int HexToRgb(string hex)
    {
        if (string.IsNullOrEmpty(hex))
            return 0;

        // Remove # if present
        hex = hex.TrimStart('#');

        if (hex.Length != 6)
            return 0;

        try
        {
            int r = Convert.ToInt32(hex.Substring(0, 2), 16);
            int g = Convert.ToInt32(hex.Substring(2, 2), 16);
            int b = Convert.ToInt32(hex.Substring(4, 2), 16);

            // PowerPoint uses BGR format
            return b << 16 | g << 8 | r;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Ensures we have an active slide to draw on.
    /// </summary>
    private void EnsureActiveSlide()
    {
        if (_activeSlide == null)
        {
            throw new InvalidOperationException("No active slide. Call BeginDraw() first.");
        }
    }
}
