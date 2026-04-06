// ============================================================
// Program.cs — Application Entry Point
// CalculatorApp | .NET 8 | Windows Forms
// ============================================================

namespace CalculatorApp;

/// <summary>
/// Main entry point for the CalculatorApp application.
/// Configures high-DPI awareness and launches the main form.
/// </summary>
internal static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        try
        {
            // Enable modern visual styles for all controls
            Application.EnableVisualStyles();

            // Set compatible text rendering for consistent font rendering
            Application.SetCompatibleTextRenderingDefault(false);

            // Enable high-DPI support (important for modern displays)
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // Launch the main calculator form
            Application.Run(new Form1());
        }
        catch (Exception ex)
        {
            System.IO.File.WriteAllText("crash_log.txt", ex.ToString());
        }
    }
}
