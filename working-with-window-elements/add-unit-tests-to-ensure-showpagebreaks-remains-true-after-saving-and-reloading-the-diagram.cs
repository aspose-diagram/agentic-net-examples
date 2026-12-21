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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram, set ShowPageBreaks, and save it
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one window to modify
                if (diagram.Windows.Count == 0)
                {
                    Window newWindow = new Window();
                    newWindow.WindowType = WindowTypeValue.Drawing;
                    newWindow.WindowState = WindowStateValue.Maximized;
                    diagram.Windows.Add(newWindow);
                }

                // Set ShowPageBreaks to true
                diagram.Windows[0].ShowPageBreaks = BOOL.True;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during save operation: {ex.Message}");
            return;
        }

        // Reload the saved diagram and verify ShowPageBreaks remains true
        try
        {
            using (Diagram reloadedDiagram = new Diagram(outputPath))
            {
                if (reloadedDiagram.Windows.Count == 0)
                {
                    throw new Exception("No windows found in the reloaded diagram.");
                }

                // Check the ShowPageBreaks property
                if (reloadedDiagram.Windows[0].ShowPageBreaks != BOOL.True)
                {
                    throw new Exception("ShowPageBreaks is not true after reloading the diagram.");
                }

                // Test passed
                Console.WriteLine("Test passed: ShowPageBreaks is true after reload.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during verification: {ex.Message}");
        }
    }
}