using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram contains at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.WriteLine("The diagram contains no pages.");
                return;
            }

            // Retrieve the first page
            Page page = diagram.Pages[0];

            // Define the shape ID to retrieve (example uses ID = 1)
            long shapeId = 1;

            // Retrieve the shape by its ID
            Shape shape = page.Shapes.GetShape(shapeId);
            if (shape == null)
            {
                Console.WriteLine($"Shape with ID {shapeId} not found on the page.");
                return;
            }

            // Access the Fill property of the shape
            Fill fill = shape.Fill;

            // Obtain the associated GradientFill object
            GradientFill gradient = fill.GradientFill;

            // Output some gradient details
            Console.WriteLine($"Gradient Enabled: {gradient.GradientEnabled.Value}");
            Console.WriteLine($"Gradient Direction: {gradient.GradientDir.Value}");
            Console.WriteLine($"Gradient Angle: {gradient.GradientAngle.Value}");
            Console.WriteLine($"Number of Gradient Stops: {gradient.GradientStops.Count}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}