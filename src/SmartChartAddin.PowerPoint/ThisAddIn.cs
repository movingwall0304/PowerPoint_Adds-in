using System;
using Microsoft.Office.Core;
using SmartChartAddin.PowerPoint.UI;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace SmartChartAddin.PowerPoint;

/// <summary>
/// VSTO Add-in entry point for Smart Chart PowerPoint Add-in.
/// </summary>
public partial class ThisAddIn
{
    private SmartChartRibbon? _ribbon;

    /// <summary>
    /// Gets the PowerPoint application instance.
    /// </summary>
    public PowerPoint.Application PowerPointApplication => Application;

    private void ThisAddIn_Startup(object sender, EventArgs e)
    {
        // Add-in initialization
        System.Diagnostics.Debug.WriteLine("Smart Chart Add-in started.");
    }

    private void ThisAddIn_Shutdown(object sender, EventArgs e)
    {
        // Cleanup
        System.Diagnostics.Debug.WriteLine("Smart Chart Add-in shutdown.");
    }

    /// <summary>
    /// Creates the custom ribbon UI.
    /// </summary>
    protected override IRibbonExtensibility CreateRibbonExtensibilityObject()
    {
        _ribbon = new SmartChartRibbon(Application);
        return _ribbon;
    }

    #region VSTO generated code

    /// <summary>
    /// Required method for Designer support.
    /// </summary>
    private void InternalStartup()
    {
        Startup += ThisAddIn_Startup;
        Shutdown += ThisAddIn_Shutdown;
    }

    #endregion
}
