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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Iterate over each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Create auto-space options with desired distances
                    AutoSpaceOptions options = new AutoSpaceOptions();
                    options.DistanceInHorizontal = 0.5;
                    options.DistanceInVertical = 0.5;

                    // Apply auto-spacing to all shapes on the current page
                    page.AutoSpaceShapes(page.Shapes, options);
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                // Write any errors that occur during processing
                Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            }
        }
    }
}