using System;
using System.IO;
using System.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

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

            // Define the target fill foreground color (hex string)
            string targetFillForegnd = "#FF0000"; // Red

            // Use LINQ to find all shapes across all pages with the matching fill foreground color
            var matchingShapes = diagram.Pages
                .SelectMany(page => page.Shapes.Cast<Shape>())
                .Where(shape =>
                    shape.Fill != null &&
                    shape.Fill.FillForegnd != null &&
                    shape.Fill.FillForegnd.Value != null &&
                    shape.Fill.FillForegnd.Value.Equals(targetFillForegnd, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Update each matching shape (e.g., change background fill color to green)
            foreach (var shape in matchingShapes)
            {
                // Ensure the Fill object is present
                if (shape.Fill != null)
                {
                    // Set a solid fill pattern
                    shape.Fill.FillPattern.Value = 1; // Solid

                    // Change background fill color to green
                    shape.Fill.FillBkgnd.Value = "#00FF00";
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}