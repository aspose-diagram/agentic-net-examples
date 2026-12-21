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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the first page
                Page page = diagram.Pages[0];

                // Retrieve a shape by its ID (example uses ID 1)
                Shape shape = page.Shapes.GetShape(1);

                // Ensure the shape uses a gradient fill pattern
                shape.Fill.FillPattern.Value = 25; // Gradient fill pattern

                // Enable gradient fill
                shape.Fill.GradientFill.GradientEnabled.Value = BOOL.True;

                // Set gradient direction (0 = horizontal)
                shape.Fill.GradientFill.GradientDir.Value = 0;

                // Clear any existing gradient stops
                shape.Fill.GradientFill.GradientStops.Clear();

                // Add new gradient stops
                shape.Fill.GradientFill.GradientStops.Add(
                    new DoubleValue(0, MeasureConst.NUM),
                    new ColorValue("#FF0000", MeasureConst.Undefined));

                shape.Fill.GradientFill.GradientStops.Add(
                    new DoubleValue(1, MeasureConst.NUM),
                    new ColorValue("#00FF00", MeasureConst.Undefined));

                // Save the updated diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}