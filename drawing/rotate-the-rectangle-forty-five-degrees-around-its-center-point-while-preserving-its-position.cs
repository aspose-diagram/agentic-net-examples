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
                // Assume we work with the first page
                Page page = diagram.Pages[0];

                // Find the first rectangle shape (master name "Rectangle") that is not deleted
                Shape? rectangleShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.False && shape.Master != null && shape.Master.Name == "Rectangle")
                    {
                        rectangleShape = shape;
                        break;
                    }
                }

                if (rectangleShape == null)
                {
                    Console.Error.WriteLine("No rectangle shape found in the diagram.");
                    return;
                }

                // Rotate the rectangle 45 degrees around its center while preserving its position
                rectangleShape.SetAngle(45.0);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}