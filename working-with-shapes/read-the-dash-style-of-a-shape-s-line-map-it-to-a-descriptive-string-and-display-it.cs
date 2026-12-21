using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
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

            // Find the first shape on the page
            Shape targetShape = null;
            foreach (Shape s in page.Shapes)
            {
                targetShape = s;
                break;
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine("No shapes found on the first page.");
                return;
            }

            // Read the line dash pattern index
            int patternIndex = (int)targetShape.Line.LinePattern.Value;

            // Map the pattern index to a descriptive string
            string patternDescription = patternIndex switch
            {
                0 => "Solid",
                1 => "Dash",
                2 => "Dot",
                3 => "DashDot",
                4 => "DashDotDot",
                _ => $"Unknown (index {patternIndex})"
            };

            // Display the result
            Console.WriteLine($"Shape ID {targetShape.ID} line dash style: {patternDescription}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}