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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Tolerance for dimension comparison
        double tolerance = 0.001;

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Access the first page (index 0)
            Page page = diagram.Pages[0];

            // Retrieve the shape with ID 1 (adjust if needed)
            long shapeId = 1;
            Shape shape = page.Shapes.GetShape(shapeId);

            // Desired new dimensions (in inches)
            double newHeight = 2.5;
            double newWidth = 3.0;

            // Set height and width using the provided methods
            shape.SetHeight(newHeight);
            shape.SetWidth(newWidth);

            // Verify that the height was set within the tolerance
            double actualHeight = shape.XForm.Height.Value;
            if (Math.Abs(actualHeight - newHeight) > tolerance)
            {
                throw new Exception($"Height verification failed. Expected: {newHeight}, Actual: {actualHeight}");
            }

            // Verify that the width was set within the tolerance
            double actualWidth = shape.XForm.Width.Value;
            if (Math.Abs(actualWidth - newWidth) > tolerance)
            {
                throw new Exception($"Width verification failed. Expected: {newWidth}, Actual: {actualWidth}");
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            // Indicate success
            Console.WriteLine("SetHeight and SetWidth tests passed successfully.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}