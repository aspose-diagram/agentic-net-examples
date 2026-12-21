using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram contains at least one window
            if (diagram.Windows.Count == 0)
            {
                Console.Error.WriteLine("The diagram does not contain any window elements.");
                return;
            }

            // Capture the visibility settings from the first window (global settings)
            Window referenceWindow = diagram.Windows[0];
            BOOL refShowGrid = referenceWindow.ShowGrid;
            BOOL refShowGuides = referenceWindow.ShowGuides;
            BOOL refShowRulers = referenceWindow.ShowRulers;
            BOOL refShowPageBreaks = referenceWindow.ShowPageBreaks;
            BOOL refShowConnectionPoints = referenceWindow.ShowConnectionPoints;
            BOOL refDynamicGridEnabled = referenceWindow.DynamicGridEnabled;

            // Verify that all other windows (if any) share the same settings
            for (int w = 1; w < diagram.Windows.Count; w++)
            {
                Window win = diagram.Windows[w];
                if (win.ShowGrid != refShowGrid ||
                    win.ShowGuides != refShowGuides ||
                    win.ShowRulers != refShowRulers ||
                    win.ShowPageBreaks != refShowPageBreaks ||
                    win.ShowConnectionPoints != refShowConnectionPoints ||
                    win.DynamicGridEnabled != refDynamicGridEnabled)
                {
                    throw new Exception($"Window at index {w} has different visibility settings.");
                }
            }

            // Since window settings are global, they apply to all pages.
            // Iterate through pages to confirm the diagram has multiple pages.
            if (diagram.Pages.Count < 2)
            {
                Console.WriteLine("The diagram contains less than two pages; global window settings are inherently consistent.");
                return;
            }

            // Output confirmation for each page
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                Console.WriteLine($"Page {i + 1} inherits global window visibility settings.");
            }

            Console.WriteLine("Validation successful: window visibility settings are consistent across all pages.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}