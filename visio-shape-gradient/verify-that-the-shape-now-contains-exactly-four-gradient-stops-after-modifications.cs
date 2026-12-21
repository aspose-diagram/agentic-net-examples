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

            // Get the first page (assumes at least one page exists)
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }
            Page page = diagram.Pages[0];

            // Retrieve the first shape on the page (assumes at least one shape exists)
            Shape targetShape = null;
            foreach (Shape shp in page.Shapes)
            {
                targetShape = shp;
                break;
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine("No shape found on the first page.");
                return;
            }

            // Ensure the shape has a gradient fill
            targetShape.Fill.FillPattern.Value = 25; // Gradient fill pattern
            targetShape.Fill.GradientFill.GradientEnabled.Value = BOOL.True;
            targetShape.Fill.GradientFill.GradientDir.Value = 0; // Direction (0 = left to right)

            // Clear any existing gradient stops
            targetShape.Fill.GradientFill.GradientStops.Clear();

            // Add four gradient stops
            targetShape.Fill.GradientFill.GradientStops.Add(
                new DoubleValue(0.0, MeasureConst.NUM),
                new ColorValue("#FF0000", MeasureConst.Undefined)); // Red at start

            targetShape.Fill.GradientFill.GradientStops.Add(
                new DoubleValue(0.33, MeasureConst.NUM),
                new ColorValue("#00FF00", MeasureConst.Undefined)); // Green

            targetShape.Fill.GradientFill.GradientStops.Add(
                new DoubleValue(0.66, MeasureConst.NUM),
                new ColorValue("#0000FF", MeasureConst.Undefined)); // Blue

            targetShape.Fill.GradientFill.GradientStops.Add(
                new DoubleValue(1.0, MeasureConst.NUM),
                new ColorValue("#FFFF00", MeasureConst.Undefined)); // Yellow at end

            // Verify that exactly four gradient stops are present
            int stopCount = targetShape.Fill.GradientFill.GradientStops.Count;
            if (stopCount == 4)
            {
                Console.WriteLine("Verification succeeded: Shape contains exactly four gradient stops.");
            }
            else
            {
                throw new Exception($"Verification failed: Expected 4 gradient stops, but found {stopCount}.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}