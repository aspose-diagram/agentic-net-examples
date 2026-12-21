using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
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
                Console.Error.WriteLine("The page contains no shapes.");
                return;
            }

            // Get the first shape on the page
            Shape shape = page.Shapes[0];

            // Access the gradient fill of the shape
            GradientFill gradientFill = shape.Fill.GradientFill;

            // Verify that gradient stops are present
            if (gradientFill == null || gradientFill.GradientStops.Count == 0)
            {
                Console.Error.WriteLine("The shape does not have any gradient stops.");
                return;
            }

            // Retrieve the gradient stop at index 0
            GradientStop firstStop = gradientFill.GradientStops[0];

            // Read the color value of the first gradient stop
            string colorValue = firstStop.Color.Value;

            // Output the color value for analysis
            Console.WriteLine($"Gradient stop 0 color: {colorValue}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}