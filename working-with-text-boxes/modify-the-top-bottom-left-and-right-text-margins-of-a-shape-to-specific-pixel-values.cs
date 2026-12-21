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

            // Access the first page.
            Page page = diagram.Pages[0];

            // Ensure the page contains at least one shape.
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("No shapes found on the first page.");
                return;
            }

            // Retrieve the first shape on the page.
            Shape shape = page.Shapes[0];

            // Define desired margins in pixels.
            int leftPixels = 10;
            int rightPixels = 10;
            int topPixels = 5;
            int bottomPixels = 5;

            // Convert pixel values to points (1 pixel ≈ 0.75 point).
            double leftPoints = leftPixels * 0.75;
            double rightPoints = rightPixels * 0.75;
            double topPoints = topPixels * 0.75;
            double bottomPoints = bottomPixels * 0.75;

            // Create DoubleValue objects with point units.
            DoubleValue leftMargin = new DoubleValue(leftPoints, MeasureConst.PT);
            DoubleValue rightMargin = new DoubleValue(rightPoints, MeasureConst.PT);
            DoubleValue topMargin = new DoubleValue(topPoints, MeasureConst.PT);
            DoubleValue bottomMargin = new DoubleValue(bottomPoints, MeasureConst.PT);

            // Apply the margins to the shape's TextBlock.
            shape.TextBlock.LeftMargin = leftMargin;
            shape.TextBlock.RightMargin = rightMargin;
            shape.TextBlock.TopMargin = topMargin;
            shape.TextBlock.BottomMargin = bottomMargin;

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}