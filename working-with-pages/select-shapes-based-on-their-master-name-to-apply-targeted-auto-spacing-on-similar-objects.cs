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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Define auto-space options (example distances)
            AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
            autoSpaceOptions.DistanceInHorizontal = 0.5; // inches
            autoSpaceOptions.DistanceInVertical = 0.5;   // inches

            // Target master name for selective processing
            string targetMasterName = "Rectangle";

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Count shapes that use the target master
                int matchingCount = 0;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Master != null && shape.Master.Name == targetMasterName && shape.Del != BOOL.True)
                    {
                        matchingCount++;
                    }
                }

                // Output information about the selection
                Console.WriteLine($"Page {page.ID}: Found {matchingCount} shape(s) with master \"{targetMasterName}\".");

                // Apply auto-spacing to all shapes on the page (closest available API)
                page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}