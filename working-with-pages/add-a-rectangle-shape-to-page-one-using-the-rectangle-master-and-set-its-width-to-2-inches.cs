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

        // Verify the input file exists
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
                // Ensure there is at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any pages.");
                    return;
                }

                // Add a rectangle shape to the first page (page index 0)
                // PinX and PinY are the coordinates of the shape's center (in inches)
                double pinX = 2.0;
                double pinY = 2.0;
                double width = 2.0;   // Desired width in inches
                double height = 1.0;  // Arbitrary height

                // Use the built‑in "Rectangle" master
                long shapeId = diagram.AddShape(pinX, pinY, width, height, "Rectangle", 0);

                // Retrieve the shape to confirm or adjust its width if needed
                Shape rectShape = diagram.Pages[0].Shapes.GetShape(shapeId);
                if (rectShape != null && rectShape.XForm != null && rectShape.XForm.Width != null)
                {
                    rectShape.XForm.Width.Value = width; // Ensure width is exactly 2 inches
                }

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