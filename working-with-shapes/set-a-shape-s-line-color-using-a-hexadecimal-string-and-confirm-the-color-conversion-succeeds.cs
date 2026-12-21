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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page (index 0) – adjust if a specific page is needed
                Page page = diagram.Pages[0];

                // Retrieve a shape by its ID; using the first shape (ID 1) as an example
                Shape shape = page.Shapes.GetShape(1);

                // Define the desired line color in hexadecimal format
                string hexColor = "#FF0000";

                // Set the shape's line color
                shape.Line.LineColor.Value = hexColor;

                // Confirm that the color was set correctly
                string actualColor = shape.Line.LineColor.Value;
                if (!string.Equals(actualColor, hexColor, StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception($"Line color verification failed. Expected: {hexColor}, Actual: {actualColor}");
                }
                else
                {
                    Console.WriteLine($"Line color set and verified successfully: {actualColor}");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}