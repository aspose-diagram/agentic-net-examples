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

        // Load diagram, modify ShowPageBreaks, and save
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one window to work with
                if (diagram.Windows.Count == 0)
                {
                    Window newWindow = new Window();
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
            Console.Error.WriteLine($"Error during modification and save: {ex.Message}");
            return;
        }

        // Reload the saved diagram and verify the property persisted
        try
        {
            using (Diagram reloadedDiagram = new Diagram(outputPath))
            {
                if (reloadedDiagram.Windows.Count == 0)
                {
                    throw new Exception("No windows found in reloaded diagram.");
                }

                // Check if ShowPageBreaks is still true
                if (reloadedDiagram.Windows[0].ShowPageBreaks != BOOL.True)
                {
                    throw new Exception("ShowPageBreaks change did not persist after reload.");
                }

                Console.WriteLine("ShowPageBreaks persisted successfully after reload.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during verification: {ex.Message}");
            return;
        }
    }
}