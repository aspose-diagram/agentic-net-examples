using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output file paths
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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Create AutoSpaceOptions with default spacing values (2 units horizontally and vertically)
            AutoSpaceOptions options = new AutoSpaceOptions();
            options.DistanceInHorizontal = 2;
            options.DistanceInVertical = 2;

            // Apply auto-spacing to each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Auto-space all shapes on the current page using the defined options
                page.AutoSpaceShapes(page.Shapes, options);
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}