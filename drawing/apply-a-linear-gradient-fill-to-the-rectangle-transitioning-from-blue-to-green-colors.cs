using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            Diagram diagram = new Diagram();

            // Use the active page (the first page) to add a rectangle shape.
            // Parameters: pinX, pinY, width, height, master name, isCalculate flag.
            long rectangleId = diagram.ActivePage.AddShape(2.0, 2.0, 4.0, 2.0, "Rectangle", false);

            // Retrieve the newly added rectangle shape.
            Shape rectangle = diagram.ActivePage.Shapes.GetShape(rectangleId);

            // Set the fill pattern to indicate a gradient fill (value 25 as per API).
            rectangle.Fill.FillPattern.Value = 25;

            // Enable gradient fill.
            rectangle.Fill.GradientFill.GradientEnabled.Value = BOOL.True;

            // Set gradient direction (0 = left to right, can be adjusted as needed).
            rectangle.Fill.GradientFill.GradientDir.Value = 0;

            // Clear any existing gradient stops.
            rectangle.Fill.GradientFill.GradientStops.Clear();

            // Add gradient stop at position 0 with blue color.
            rectangle.Fill.GradientFill.GradientStops.Add(
                new DoubleValue(0, MeasureConst.NUM),
                new ColorValue("#0000FF", MeasureConst.Undefined));

            // Add gradient stop at position 1 with green color.
            rectangle.Fill.GradientFill.GradientStops.Add(
                new DoubleValue(1, MeasureConst.NUM),
                new ColorValue("#00FF00", MeasureConst.Undefined));

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}