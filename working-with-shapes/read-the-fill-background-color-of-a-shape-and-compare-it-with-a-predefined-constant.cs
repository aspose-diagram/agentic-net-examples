using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Predefined fill background color to compare against (hex string)
        const string ExpectedFillColor = "#FF0000";

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Get the first page (index 0)
            Page page = diagram.Pages[0];

            // Retrieve a shape by its ID (example uses ID 1)
            Shape shape = page.Shapes.GetShape(1);

            // Read the fill background color value
            string actualColor = shape.Fill.FillBkgnd?.Value ?? string.Empty;

            // Compare with the expected constant (case‑insensitive)
            if (string.Equals(actualColor, ExpectedFillColor, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Fill background color matches the expected value.");
            }
            else
            {
                Console.WriteLine($"Fill background color does not match. Expected: {ExpectedFillColor}, Actual: {actualColor}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}