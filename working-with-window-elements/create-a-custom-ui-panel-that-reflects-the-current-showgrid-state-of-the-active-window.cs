using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input diagram path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the specified file
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one window; add a default one if none exist
            if (diagram.Windows.Count == 0)
            {
                Window defaultWindow = new Window();
                defaultWindow.WindowType = WindowTypeValue.Drawing;
                defaultWindow.WindowState = WindowStateValue.Restored;
                defaultWindow.WindowWidth = 800;
                defaultWindow.WindowHeight = 600;
                diagram.Windows.Add(defaultWindow);
            }

            // Retrieve the first (active) window
            Window activeWindow = diagram.Windows[0];

            // Read the ShowGrid property
            BOOL showGridState = activeWindow.ShowGrid;

            // Display the current ShowGrid state in the console (simulating a UI panel)
            Console.WriteLine("=== Custom UI Panel ===");
            Console.WriteLine($"ShowGrid is currently set to: {(showGridState == BOOL.True ? "Enabled" : "Disabled")}");

            // Optional: allow user to toggle the ShowGrid state via console input
            Console.Write("Toggle ShowGrid? (y/n): ");
            string? response = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(response) && response.Trim().ToLower() == "y")
            {
                // Toggle the state
                activeWindow.ShowGrid = (showGridState == BOOL.True) ? BOOL.False : BOOL.True;

                // Save the diagram to reflect the change
                string outputPath = "output.vsdx";
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"ShowGrid state toggled and diagram saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}