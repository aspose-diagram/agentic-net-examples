using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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

        try
        {
            // Load the diagram within a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page (assumes at least one page is present)
                Page page = diagram.Pages[0];

                // Retrieve a shape by its ID (example uses shape ID 1)
                long shapeId = 1;
                Shape shape = page.Shapes.GetShape(shapeId);

                // TODO: Enable text wrapping for the shape's text block.
                // The current Aspose.Diagram API version does not expose a Wrap property on TextBlock.
                // If a wrapping feature becomes available, it should be set here, e.g.,
                // shape.TextBlock.Wrap.Value = BOOL.True;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}