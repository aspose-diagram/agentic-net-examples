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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Find the first non-deleted shape on the page
                Shape targetShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.False)
                    {
                        targetShape = shape;
                        break;
                    }
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No non-deleted shape found on the first page.");
                    return;
                }

                // Enable gradient fill
                targetShape.Fill.FillPattern.Value = 25; // Gradient fill pattern
                targetShape.Fill.GradientFill.GradientEnabled.Value = BOOL.True;

                // Clear existing gradient stops
                targetShape.Fill.GradientFill.GradientStops.Clear();

                // Add a new gradient stop at position 0.25 with yellow color (RGB 255,255,0)
                targetShape.Fill.GradientFill.GradientStops.Add(
                    new DoubleValue(0.25, MeasureConst.NUM),
                    new ColorValue("#FFFF00", MeasureConst.Undefined));

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}