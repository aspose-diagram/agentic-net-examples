using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Configure AutoSpaceOptions with negative spacing to overlap shapes
            AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
            autoSpaceOptions.DistanceInHorizontal = -0.5; // negative horizontal spacing
            autoSpaceOptions.DistanceInVertical = -0.5;   // negative vertical spacing

            // Apply auto-spacing to each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Auto-space all shapes on the page using the negative spacing options
                page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
            }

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