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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure auto-space options (example distances)
                AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
                autoSpaceOptions.DistanceInHorizontal = 0.5;
                autoSpaceOptions.DistanceInVertical = 0.5;

                // Iterate through all pages and apply auto-spacing
                foreach (Page page in diagram.Pages)
                {
                    // Auto-space all shapes on the current page
                    page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}