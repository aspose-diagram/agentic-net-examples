using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Create AutoSpaceOptions and set a custom vertical distance.
            AutoSpaceOptions options = new AutoSpaceOptions();
            // Define the vertical gap between shapes (in points or appropriate units).
            options.DistanceInVertical = 5; // Adjust this value as needed.

            // Apply auto-spacing to each page in the diagram.
            foreach (Page page in diagram.Pages)
            {
                // Auto-space the shapes on the current page using the configured options.
                page.AutoSpaceShapes(page.Shapes, options);
            }

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}