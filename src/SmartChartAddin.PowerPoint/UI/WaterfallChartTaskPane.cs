using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SmartChartAddin.Core.Charts;
using SmartChartAddin.Core.Data.Models;
using SmartChartAddin.PowerPoint.Rendering;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace SmartChartAddin.PowerPoint.UI;

/// <summary>
/// TaskPane control for configuring and inserting waterfall charts.
/// </summary>
public class WaterfallChartTaskPane : UserControl
{
    private readonly PowerPoint.Application _application;

    // UI Controls
    private DataGridView _dataGrid = null!;
    private Button _insertButton = null!;
    private Button _addRowButton = null!;
    private Button _removeRowButton = null!;
    private GroupBox _optionsGroup = null!;
    private CheckBox _showValuesCheckbox = null!;
    private CheckBox _showLabelsCheckbox = null!;
    private ComboBox _colorSchemeCombo = null!;

    public WaterfallChartTaskPane(PowerPoint.Application application)
    {
        _application = application;
        InitializeComponent();
        LoadSampleData();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        // Main layout
        Width = 300;
        Height = 600;
        BackColor = Color.White;
        Padding = new Padding(10);

        // Title
        var titleLabel = new Label
        {
            Text = "Waterfall Chart",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(10, 10)
        };
        Controls.Add(titleLabel);

        // Data Grid
        _dataGrid = new DataGridView
        {
            Location = new Point(10, 45),
            Width = 270,
            Height = 250,
            AllowUserToAddRows = true,
            AllowUserToDeleteRows = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        // Add columns
        _dataGrid.Columns.Add("Label", "Label");
        _dataGrid.Columns.Add("Value", "Value");

        var typeColumn = new DataGridViewComboBoxColumn
        {
            Name = "Type",
            HeaderText = "Type",
            Items = { "Start", "Delta", "Subtotal", "Total" }
        };
        _dataGrid.Columns.Add(typeColumn);

        Controls.Add(_dataGrid);

        // Row buttons
        _addRowButton = new Button
        {
            Text = "+ Add",
            Location = new Point(10, 300),
            Width = 80,
            Height = 28
        };
        _addRowButton.Click += AddRowButton_Click;
        Controls.Add(_addRowButton);

        _removeRowButton = new Button
        {
            Text = "- Remove",
            Location = new Point(100, 300),
            Width = 80,
            Height = 28
        };
        _removeRowButton.Click += RemoveRowButton_Click;
        Controls.Add(_removeRowButton);

        // Options group
        _optionsGroup = new GroupBox
        {
            Text = "Options",
            Location = new Point(10, 340),
            Width = 270,
            Height = 120
        };

        _showValuesCheckbox = new CheckBox
        {
            Text = "Show value labels",
            Location = new Point(15, 25),
            Checked = true,
            AutoSize = true
        };
        _optionsGroup.Controls.Add(_showValuesCheckbox);

        _showLabelsCheckbox = new CheckBox
        {
            Text = "Show category labels",
            Location = new Point(15, 50),
            Checked = true,
            AutoSize = true
        };
        _optionsGroup.Controls.Add(_showLabelsCheckbox);

        var colorLabel = new Label
        {
            Text = "Color scheme:",
            Location = new Point(15, 80),
            AutoSize = true
        };
        _optionsGroup.Controls.Add(colorLabel);

        _colorSchemeCombo = new ComboBox
        {
            Location = new Point(100, 77),
            Width = 150,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _colorSchemeCombo.Items.AddRange(new[] { "Default", "Blue", "Green", "Monochrome" });
        _colorSchemeCombo.SelectedIndex = 0;
        _optionsGroup.Controls.Add(_colorSchemeCombo);

        Controls.Add(_optionsGroup);

        // Insert button
        _insertButton = new Button
        {
            Text = "Insert Chart",
            Location = new Point(10, 480),
            Width = 270,
            Height = 40,
            BackColor = Color.FromArgb(76, 175, 80),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        _insertButton.FlatAppearance.BorderSize = 0;
        _insertButton.Click += InsertButton_Click;
        Controls.Add(_insertButton);

        ResumeLayout(false);
    }

    private void LoadSampleData()
    {
        _dataGrid.Rows.Add("Revenue", "1000", "Start");
        _dataGrid.Rows.Add("Sales Growth", "150", "Delta");
        _dataGrid.Rows.Add("New Products", "80", "Delta");
        _dataGrid.Rows.Add("COGS", "-350", "Delta");
        _dataGrid.Rows.Add("Gross Profit", "", "Subtotal");
        _dataGrid.Rows.Add("Marketing", "-100", "Delta");
        _dataGrid.Rows.Add("R&D", "-80", "Delta");
        _dataGrid.Rows.Add("Net Income", "", "Total");
    }

    private void AddRowButton_Click(object? sender, EventArgs e)
    {
        _dataGrid.Rows.Add("New Item", "0", "Delta");
    }

    private void RemoveRowButton_Click(object? sender, EventArgs e)
    {
        if (_dataGrid.SelectedRows.Count > 0 && !_dataGrid.SelectedRows[0].IsNewRow)
        {
            _dataGrid.Rows.Remove(_dataGrid.SelectedRows[0]);
        }
        else if (_dataGrid.CurrentRow != null && !_dataGrid.CurrentRow.IsNewRow)
        {
            _dataGrid.Rows.Remove(_dataGrid.CurrentRow);
        }
    }

    private void InsertButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var dataPoints = CollectDataFromGrid();

            if (dataPoints.Count == 0)
            {
                MessageBox.Show("Please enter at least one data point.",
                    "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var renderer = new PowerPointShapeRenderer(_application);
            var builder = new WaterfallChartBuilder(renderer);

            var options = new WaterfallLayoutOptions
            {
                ChartLeft = 50,
                ChartTop = 100,
                ChartWidth = 620,
                ChartHeight = 380,
                ShowValueLabels = _showValuesCheckbox.Checked,
                ShowCategoryLabels = _showLabelsCheckbox.Checked
            };

            builder.Build(dataPoints, options);

            MessageBox.Show("Chart inserted successfully!",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private List<WaterfallDataPoint> CollectDataFromGrid()
    {
        var dataPoints = new List<WaterfallDataPoint>();

        foreach (DataGridViewRow row in _dataGrid.Rows)
        {
            if (row.IsNewRow) continue;

            var label = row.Cells["Label"].Value?.ToString();
            var valueStr = row.Cells["Value"].Value?.ToString();
            var typeStr = row.Cells["Type"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(label)) continue;

            double value = 0;
            if (!string.IsNullOrWhiteSpace(valueStr))
            {
                double.TryParse(valueStr, out value);
            }

            var type = typeStr switch
            {
                "Start" => WaterfallType.Start,
                "Subtotal" => WaterfallType.Subtotal,
                "Total" => WaterfallType.Total,
                _ => WaterfallType.Delta
            };

            dataPoints.Add(new WaterfallDataPoint(label, value, type));
        }

        return dataPoints;
    }
}
