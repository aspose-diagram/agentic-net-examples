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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Assume we work with the first page
            Page page = diagram.Pages[0];

            // Retrieve the shape with ID 1 (adjust as needed)
            Shape shape = page.Shapes.GetShape(1);
            if (shape == null)
            {
                Console.Error.WriteLine("Shape with ID 1 not found.");
                return;
            }

            // Get current width and height (in inches)
            double currentWidth = shape.XForm.Width.Value;
            double currentHeight = shape.XForm.Height.Value;

            // Apply scaling factor of 1.2
            double scaledWidth = currentWidth * 1.2;
            double scaledHeight = currentHeight * 1.2;

            // Set the new width and height using SetWidth and SetHeight
            shape.SetWidth(scaledWidth);
            shape.SetHeight(scaledHeight);

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}