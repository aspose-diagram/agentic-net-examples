using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Find the first shape on the page
                Shape? targetShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    targetShape = shape;
                    break;
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No shapes found on the first page.");
                    return;
                }

                // New absolute coordinates to move the shape to
                double newPinX = 5.0;
                double newPinY = 7.0;

                // Move the shape by setting its PinX and PinY values
                targetShape.XForm.PinX.Value = newPinX;
                targetShape.XForm.PinY.Value = newPinY;

                // Retrieve the updated PinX and PinY values
                double actualPinX = targetShape.XForm.PinX.Value;
                double actualPinY = targetShape.XForm.PinY.Value;

                // Output the coordinates to confirm the move
                Console.WriteLine($"Shape ID {targetShape.ID} moved to PinX = {actualPinX}, PinY = {actualPinY}");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}