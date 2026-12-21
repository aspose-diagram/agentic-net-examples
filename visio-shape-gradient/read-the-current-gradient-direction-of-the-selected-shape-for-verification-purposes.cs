using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // ID of the shape whose gradient direction we want to read
        long shapeId = 1; // adjust as needed

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Get the active page (or you can retrieve a specific page by name)
            Page page = diagram.ActivePage;

            // Retrieve the shape by its ID
            Shape shape = page.Shapes.GetShape(shapeId);
            if (shape == null)
            {
                Console.Error.WriteLine($"Shape with ID {shapeId} not found on the active page.");
                return;
            }

            // Ensure the shape has a gradient fill defined
            if (shape.Fill == null || shape.Fill.GradientFill == null || shape.Fill.GradientFill.GradientDir == null)
            {
                Console.WriteLine("The selected shape does not have a gradient fill or gradient direction defined.");
                return;
            }

            // Read the current gradient direction value
            double gradientDirection = shape.Fill.GradientFill.GradientDir.Value;

            // Output the gradient direction for verification
            Console.WriteLine($"Gradient direction of shape ID {shapeId}: {gradientDirection}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}