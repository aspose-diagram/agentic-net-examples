using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Get the active page.
            Page page = diagram.ActivePage;

            // Ensure the page contains at least one shape.
            if (page.Shapes.Count == 0)
            {
                Console.WriteLine("The diagram contains no shapes on the active page.");
                return;
            }

            // Retrieve the first shape on the page.
            Shape shape = page.Shapes[0];

            // Access the gradient fill angle of the shape.
            // GradientAngle is stored in degrees.
            double gradientAngle = shape.Fill.GradientFill.GradientAngle.Value;

            // Output the gradient angle.
            Console.WriteLine($"Gradient angle of the selected shape: {gradientAngle} degrees");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}