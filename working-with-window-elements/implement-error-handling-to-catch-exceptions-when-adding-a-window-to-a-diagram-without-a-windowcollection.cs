using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                try
                {
                    // Attempt to add a new window to the diagram
                    Window window = new Window();
                    window.WindowState = WindowStateValue.Maximized;
                    window.WindowHeight = 600;
                    window.WindowWidth = 800;
                    window.WindowType = WindowTypeValue.Drawing;

                    // Add the window to the diagram's WindowCollection
                    diagram.Windows.Add(window);
                }
                catch (Exception ex)
                {
                    // Handle errors that occur when adding a window (e.g., missing WindowCollection)
                    Console.Error.WriteLine($"Error adding window: {ex.Message}");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Handle any unexpected errors during diagram processing
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}