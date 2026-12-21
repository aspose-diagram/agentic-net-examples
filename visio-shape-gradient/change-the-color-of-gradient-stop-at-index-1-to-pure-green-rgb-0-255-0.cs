using System;
using System.IO;
using System.Collections.Generic;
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

            // Get the first page (index 0)
            Page page = diagram.Pages[0];

            // Get the shape with ID 1 on the page
            Shape shape = page.Shapes.GetShape(1);

            // Ensure the shape uses a gradient fill
            shape.Fill.FillPattern.Value = 25; // Gradient fill pattern
            shape.Fill.GradientFill.GradientEnabled.Value = BOOL.True;

            // Access the gradient fill object
            GradientFill gradientFill = shape.Fill.GradientFill;

            // Collect existing gradient stops, modifying the stop at index 1 to pure green
            List<Tuple<DoubleValue, ColorValue>> updatedStops = new List<Tuple<DoubleValue, ColorValue>>();
            int stopIndex = 0;
            foreach (GradientStop stop in gradientFill.GradientStops)
            {
                // Preserve the position value
                DoubleValue position = new DoubleValue(stop.Position.Value, MeasureConst.NUM);

                // Determine the color value (replace with green at index 1)
                string colorHex = stop.Color.Value;
                if (stopIndex == 1)
                {
                    colorHex = "#00FF00"; // Pure green
                }
                ColorValue color = new ColorValue(colorHex, MeasureConst.Undefined);

                updatedStops.Add(new Tuple<DoubleValue, ColorValue>(position, color));
                stopIndex++;
            }

            // Clear existing stops and re-add the updated collection
            gradientFill.GradientStops.Clear();
            foreach (Tuple<DoubleValue, ColorValue> pair in updatedStops)
            {
                gradientFill.GradientStops.Add(pair.Item1, pair.Item2);
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}