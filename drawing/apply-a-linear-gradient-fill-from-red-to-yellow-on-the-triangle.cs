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

        // Verify input file exists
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
                // Assume the triangle is the first shape on the first page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("Page contains no shapes.");
                    return;
                }

                // Retrieve the first shape (expected to be the triangle)
                Shape triangle = page.Shapes[0];

                // Enable gradient fill
                triangle.Fill.FillPattern.Value = 25; // Gradient fill pattern
                triangle.Fill.GradientFill.GradientEnabled.Value = BOOL.True;

                // Set gradient direction (0 = horizontal left to right)
                triangle.Fill.GradientFill.GradientDir.Value = 0;

                // Clear any existing gradient stops
                triangle.Fill.GradientFill.GradientStops.Clear();

                // Add gradient stop at position 0 (red)
                triangle.Fill.GradientFill.GradientStops.Add(
                    new DoubleValue(0, MeasureConst.NUM),
                    new ColorValue("#FF0000", MeasureConst.Undefined));

                // Add gradient stop at position 1 (yellow)
                triangle.Fill.GradientFill.GradientStops.Add(
                    new DoubleValue(1, MeasureConst.NUM),
                    new ColorValue("#FFFF00", MeasureConst.Undefined));

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}