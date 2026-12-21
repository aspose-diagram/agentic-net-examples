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

        // Desired dimensions (in inches)
        double newWidth = 3.0;
        double newHeight = 2.0;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Access the first page of the diagram
            Page page = diagram.Pages[0];

            // Identify the shape to resize (using shape ID 1 as an example)
            long shapeId = 1;
            Shape shape = page.Shapes.GetShape(shapeId);

            // Ensure the shape was found
            if (shape == null)
            {
                Console.Error.WriteLine($"Shape with ID {shapeId} not found.");
                return;
            }

            // Set the new width and height for the shape
            shape.XForm.Width.Value = newWidth;
            shape.XForm.Height.Value = newHeight;

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            Console.WriteLine("Shape resized and diagram saved successfully.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}