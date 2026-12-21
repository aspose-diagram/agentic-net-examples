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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one window; add a default one if missing
            if (diagram.Windows.Count == 0)
            {
                Window defaultWindow = new Window();
                defaultWindow.WindowType = WindowTypeValue.Drawing;
                defaultWindow.WindowState = WindowStateValue.Restored;
                diagram.Windows.Add(defaultWindow);
            }

            // Retrieve the first window (the main application window)
            Window window = diagram.Windows[0];

            // Restore default visibility settings for grid, guides, rulers, and page breaks
            window.ShowGrid = BOOL.True;
            window.ShowGuides = BOOL.True;
            window.ShowRulers = BOOL.True;
            window.ShowPageBreaks = BOOL.True;

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}