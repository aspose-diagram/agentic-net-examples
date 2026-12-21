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

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Ensure the page has at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The first page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the page
            Shape shape = null;
            foreach (Shape s in page.Shapes)
            {
                shape = s;
                break;
            }

            if (shape == null)
            {
                Console.Error.WriteLine("Failed to retrieve a shape from the page.");
                return;
            }

            // Access the gradient fill of the shape
            GradientFill gradientFill = shape.Fill?.GradientFill;
            if (gradientFill == null)
            {
                Console.Error.WriteLine("The shape does not have a gradient fill.");
                return;
            }

            // Verify that there is at least one gradient stop
            if (gradientFill.GradientStops == null || gradientFill.GradientStops.Count == 0)
            {
                Console.Error.WriteLine("No gradient stops are defined for the shape.");
                return;
            }

            // Access the gradient stop at index 0
            GradientStop firstStop = gradientFill.GradientStops[0];

            // Read the position value of the stop
            double position = firstStop.Position?.Value ?? double.NaN;

            // Output the position for verification
            Console.WriteLine($"Gradient stop 0 position: {position}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}