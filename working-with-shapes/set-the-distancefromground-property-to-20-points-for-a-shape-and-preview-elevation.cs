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
            // Load the Visio diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Find the first shape that is not marked as deleted
                Shape targetShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del != BOOL.True)
                    {
                        targetShape = shape;
                        break;
                    }
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No visible shape found on the first page.");
                    return;
                }

                // Set DistanceFromGround to 20 points (the property expects a double value)
                targetShape.ThreeDFormat.DistanceFromGround.Value = 20.0;

                // NOTE: The Aspose.Diagram API does not expose a PreviewElevation property.
                // As a substitute, we only set the DistanceFromGround value. If preview elevation
                // functionality is required, it would need to be handled via a different API or
                // external processing.

                // Output the new value for verification
                Console.WriteLine($"Shape ID {targetShape.ID} DistanceFromGround set to {targetShape.ThreeDFormat.DistanceFromGround.Value}");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}