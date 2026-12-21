using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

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

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page (any page can be used)
            Page page = diagram.Pages[0];

            // ------------------------------------------------------------
            // Example 1: Auto-space shapes using default spacing options
            // ------------------------------------------------------------
            AutoSpaceOptions defaultOptions = new AutoSpaceOptions();
            // Apply auto-spacing with default distances
            page.AutoSpaceShapes(page.Shapes, defaultOptions);

            // ------------------------------------------------------------
            // Example 2: Auto-space shapes with custom horizontal and vertical distances
            // ------------------------------------------------------------
            AutoSpaceOptions customOptions = new AutoSpaceOptions();
            // Set custom spacing distances (in inches)
            customOptions.DistanceInHorizontal = 2.0; // Horizontal distance between shapes
            customOptions.DistanceInVertical = 2.0;   // Vertical distance between shapes
            // Apply auto-spacing with the custom options
            page.AutoSpaceShapes(page.Shapes, customOptions);

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            Console.WriteLine("Auto-spacing applied successfully and diagram saved.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}