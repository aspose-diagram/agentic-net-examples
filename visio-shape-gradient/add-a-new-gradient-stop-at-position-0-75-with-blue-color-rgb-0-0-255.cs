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
                // Find the first non-deleted shape on the first page
                Shape targetShape = null;
                if (diagram.Pages.Count > 0)
                {
                    Page firstPage = diagram.Pages[0];
                    foreach (Shape shape in firstPage.Shapes)
                    {
                        if (shape.Del == BOOL.False)
                        {
                            targetShape = shape;
                            break;
                        }
                    }
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No suitable shape found to modify.");
                    return;
                }

                // Ensure the shape has a gradient fill
                targetShape.Fill.FillPattern.Value = 25; // Gradient fill pattern
                targetShape.Fill.GradientFill.GradientEnabled.Value = BOOL.True;

                // Clear existing gradient stops
                targetShape.Fill.GradientFill.GradientStops.Clear();

                // Add new gradient stop at position 0.75 with blue color (RGB 0,0,255)
                targetShape.Fill.GradientFill.GradientStops.Add(
                    new DoubleValue(0.75, MeasureConst.NUM),
                    new ColorValue("#0000FF", MeasureConst.Undefined));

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