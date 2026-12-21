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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Check if the shape has a gradient fill enabled
                    if (shape.Fill != null &&
                        shape.Fill.GradientFill != null &&
                        shape.Fill.GradientFill.GradientEnabled != null &&
                        shape.Fill.GradientFill.GradientEnabled.Value == BOOL.True)
                    {
                        // Retrieve the current gradient stop count
                        int stopCount = shape.Fill.GradientFill.GradientStops.Count;
                        Console.WriteLine($"Shape ID {shape.ID} has {stopCount} gradient stop(s).");

                        // Ensure there are at least three gradient stops
                        if (stopCount < 3)
                        {
                            // Clear existing stops and add three default stops
                            shape.Fill.GradientFill.GradientStops.Clear();

                            // Add stop at position 0 (red)
                            shape.Fill.GradientFill.GradientStops.Add(
                                new DoubleValue(0, MeasureConst.NUM),
                                new ColorValue("#FF0000", MeasureConst.Undefined));

                            // Add stop at position 0.5 (green)
                            shape.Fill.GradientFill.GradientStops.Add(
                                new DoubleValue(0.5, MeasureConst.NUM),
                                new ColorValue("#00FF00", MeasureConst.Undefined));

                            // Add stop at position 1 (blue)
                            shape.Fill.GradientFill.GradientStops.Add(
                                new DoubleValue(1, MeasureConst.NUM),
                                new ColorValue("#0000FF", MeasureConst.Undefined));

                            Console.WriteLine($"Added three gradient stops to shape ID {shape.ID}.");
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}