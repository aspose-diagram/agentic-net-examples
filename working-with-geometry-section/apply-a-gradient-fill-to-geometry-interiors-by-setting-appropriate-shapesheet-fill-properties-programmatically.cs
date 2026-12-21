using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Process the first page (or all pages if needed).
            if (diagram.Pages.Count > 0)
            {
                // Get the first page by index.
                Page page = diagram.Pages[0];

                // Iterate through all shapes on the page.
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Skip deleted shapes.
                    if (shape.Del == BOOL.True)
                        continue;

                    // Apply gradient fill to the shape.
                    // Set fill pattern to gradient (value 25).
                    shape.Fill.FillPattern.Value = 25;

                    // Enable gradient fill.
                    shape.Fill.GradientFill.GradientEnabled.Value = BOOL.True;

                    // Set gradient direction (0 = horizontal, adjust as needed).
                    shape.Fill.GradientFill.GradientDir.Value = 0;

                    // Clear any existing gradient stops.
                    shape.Fill.GradientFill.GradientStops.Clear();

                    // Add a start color stop at position 0 (e.g., blue).
                    shape.Fill.GradientFill.GradientStops.Add(
                        new DoubleValue(0, MeasureConst.NUM),
                        new ColorValue("#0000FF", MeasureConst.Undefined));

                    // Add an end color stop at position 1 (e.g., green).
                    shape.Fill.GradientFill.GradientStops.Add(
                        new DoubleValue(1, MeasureConst.NUM),
                        new ColorValue("#00FF00", MeasureConst.Undefined));
                }
            }

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}