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

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Preserve existing paragraph formatting by not modifying shape.Paras or shape.Chars

                    // Apply gradient fill
                    shape.Fill.FillPattern.Value = 25; // Gradient pattern
                    shape.Fill.GradientFill.GradientEnabled.Value = BOOL.True; // Enable gradient
                    shape.Fill.GradientFill.GradientDir.Value = 0; // Direction (0 = left to right)

                    // Clear any existing gradient stops
                    shape.Fill.GradientFill.GradientStops.Clear();

                    // Add new gradient stops (example: red to green)
                    shape.Fill.GradientFill.GradientStops.Add(
                        new DoubleValue(0, MeasureConst.NUM),
                        new ColorValue("#FF0000", MeasureConst.Undefined));

                    shape.Fill.GradientFill.GradientStops.Add(
                        new DoubleValue(1, MeasureConst.NUM),
                        new ColorValue("#00FF00", MeasureConst.Undefined));
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}