using System;
using System.IO;
using System.Globalization;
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

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Ensure the page has at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.WriteLine("The page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the page
            Shape shape = page.Shapes[0];

            // Extract the line color value (expected format: "#RRGGBB")
            string lineColor = shape.Line.LineColor.Value;

            if (string.IsNullOrEmpty(lineColor))
            {
                Console.WriteLine("Line color is not set for the shape.");
                return;
            }

            // Remove leading '#' if present
            if (lineColor.StartsWith("#"))
                lineColor = lineColor.Substring(1);

            // Validate hex length
            if (lineColor.Length != 6)
            {
                Console.WriteLine($"Unexpected line color format: {shape.Line.LineColor.Value}");
                return;
            }

            // Parse RGB components from hex string
            int r = int.Parse(lineColor.Substring(0, 2), NumberStyles.HexNumber);
            int g = int.Parse(lineColor.Substring(2, 2), NumberStyles.HexNumber);
            int b = int.Parse(lineColor.Substring(4, 2), NumberStyles.HexNumber);

            // Output the RGB components
            Console.WriteLine($"Line Color RGB: R={r}, G={g}, B={b}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}