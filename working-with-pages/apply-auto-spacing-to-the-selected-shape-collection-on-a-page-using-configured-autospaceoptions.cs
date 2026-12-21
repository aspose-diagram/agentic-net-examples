using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Configure auto-space options
                AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
                autoSpaceOptions.DistanceInHorizontal = 0.5; // horizontal spacing
                autoSpaceOptions.DistanceInVertical = 0.5;   // vertical spacing

                // Apply auto-spacing to each page's shapes
                foreach (Page page in diagram.Pages)
                {
                    // Auto-space all shapes on the page using the configured options
                    page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                // Output any errors that occur during processing
                Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            }
        }
    }
}