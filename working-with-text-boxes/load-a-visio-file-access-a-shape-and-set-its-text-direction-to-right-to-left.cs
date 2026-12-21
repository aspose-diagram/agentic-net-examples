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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the first page (index 0)
            Page page = diagram.Pages[0];

            // Retrieve a shape by its ID (example uses ID = 1)
            long shapeId = 1;
            Shape shape = page.Shapes.GetShape(shapeId);

            // Set the text direction.
            // Aspose.Diagram supports Horizontal and Vertical directions.
            // Right-to-left is not directly available, so we use Horizontal as the closest alternative.
            shape.TextBlock.TextDirection.Value = TextDirectionValue.Horizontal;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}