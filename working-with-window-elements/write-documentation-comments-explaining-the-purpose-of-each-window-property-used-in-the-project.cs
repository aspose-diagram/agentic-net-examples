using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one window; add a default window if none exist
            if (diagram.Windows.Count == 0)
            {
                Window defaultWindow = new Window();
                // Set the window type to a drawing window
                defaultWindow.WindowType = WindowTypeValue.Drawing;
                // Set the initial state to restored (normal)
                defaultWindow.WindowState = WindowStateValue.Restored;
                // Set default dimensions
                defaultWindow.WindowWidth = 800;
                defaultWindow.WindowHeight = 600;
                diagram.Windows.Add(defaultWindow);
            }

            // Retrieve the first window for demonstration
            Window window = diagram.Windows[0];

            // Show grid lines in the window
            window.ShowGrid = BOOL.True;

            // Show guide lines in the window
            window.ShowGuides = BOOL.True;

            // Show rulers in the window
            window.ShowRulers = BOOL.True;

            // Show page break indicators in the window
            window.ShowPageBreaks = BOOL.True;

            // Enable the dynamic grid feature for automatic alignment
            window.DynamicGridEnabled = BOOL.True;

            // Show connection points on shapes within the window
            window.ShowConnectionPoints = BOOL.True;

            // Define the type of the window (e.g., Drawing, Stencil, Sheet, Icon)
            window.WindowType = WindowTypeValue.Drawing;

            // Set the visual state of the window to maximized
            window.WindowState = WindowStateValue.Maximized;

            // Set the width of the window (internal units)
            window.WindowWidth = 1200;

            // Set the height of the window (internal units)
            window.WindowHeight = 800;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine("Diagram saved with updated window settings.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}