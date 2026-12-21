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
            // Load the Visio diagram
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
            Shape shape = page.Shapes[0];

            // Access the inherited fill information
            var inheritFill = shape.InheritFill;

            // Output inherited fill properties
            Console.WriteLine("Inherited Fill Settings:");
            Console.WriteLine($"  Fill Foreground Color: {inheritFill.FillForegnd?.Value}");
            Console.WriteLine($"  Fill Background Color: {inheritFill.FillBkgnd?.Value}");
            Console.WriteLine($"  Fill Pattern: {inheritFill.FillPattern?.Value}");
            Console.WriteLine($"  Shadow Foreground Color: {inheritFill.ShdwForegnd?.Value}");
            Console.WriteLine($"  Shadow Background Color: {inheritFill.ShdwBkgnd?.Value}");
            Console.WriteLine($"  Shadow Pattern: {inheritFill.ShdwPattern?.Value}");
            Console.WriteLine($"  Shape Shadow Type: {inheritFill.ShapeShdwType?.Value}");
            Console.WriteLine($"  Shadow Oblique Angle: {inheritFill.ShapeShdwObliqueAngle?.Value}");
            Console.WriteLine($"  Shadow Offset X: {inheritFill.ShapeShdwOffsetX?.Value}");
            Console.WriteLine($"  Shadow Offset Y: {inheritFill.ShapeShdwOffsetY?.Value}");
            Console.WriteLine($"  Shadow Scale Factor: {inheritFill.ShapeShdwScaleFactor?.Value}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}