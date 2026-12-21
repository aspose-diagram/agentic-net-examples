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
                // Locate the first rectangle shape on any page
                Shape? rectangleShape = null;
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify rectangle by master name
                        if (shape.Master != null && shape.Master.Name == "Rectangle")
                        {
                            rectangleShape = shape;
                            break;
                        }
                    }
                    if (rectangleShape != null)
                        break;
                }

                if (rectangleShape == null)
                {
                    Console.Error.WriteLine("No rectangle shape found in the diagram.");
                    return;
                }

                // Apply drop shadow effect
                // Set simple shadow type
                rectangleShape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;
                // Set shadow color to black
                rectangleShape.Fill.ShdwForegnd.Value = "#000000";
                // Set shadow opacity to 30% (0.3)
                rectangleShape.Fill.ShdwForegndTrans.Value = 0.3;
                // Set shadow offset X and Y to 5 pixels (approx. 5/72 inches)
                double offsetInInches = 5.0 / 72.0;
                rectangleShape.Fill.ShapeShdwOffsetX.Value = offsetInInches;
                rectangleShape.Fill.ShapeShdwOffsetY.Value = offsetInInches;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}