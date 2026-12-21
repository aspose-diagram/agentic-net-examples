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
            // Load the existing diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page (or create one if none exist)
                Page page = diagram.Pages[0];

                // Define points for a diamond of 2"x2" (centered at (1,1))
                // Points: (0,1) -> (1,0) -> (2,1) -> (1,2) -> (0,1)
                double[] diamondPoints = new double[] { 0, 1, 1, 0, 2, 1, 1, 2, 0, 1 };

                // Draw the diamond shape on the page
                long shapeId = page.DrawPolyline(diamondPoints);

                // Retrieve the created shape
                Shape diamondShape = page.Shapes.GetShape(shapeId);

                // Set the size to 2 inches by 2 inches
                diamondShape.XForm.Width.Value = 2.0;
                diamondShape.XForm.Height.Value = 2.0;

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