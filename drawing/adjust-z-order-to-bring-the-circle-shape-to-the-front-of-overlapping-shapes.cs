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

            // Work with the first page (assumes the circle is on this page)
            Page page = diagram.Pages[0];

            // Find the circle shape (Ellipse master with equal width and height)
            Shape circleShape = null;
            for (int i = 0; i < page.Shapes.Count; i++)
            {
                Shape shape = page.Shapes[i];
                if (shape.Master != null && shape.Master.Name == "Ellipse")
                {
                    double width = shape.XForm.Width.Value;
                    double height = shape.XForm.Height.Value;
                    if (Math.Abs(width - height) < 0.001)
                    {
                        circleShape = shape;
                        break;
                    }
                }
            }

            if (circleShape != null)
            {
                // Bring the circle shape to the front of overlapping shapes
                circleShape.BringToFront();
            }
            else
            {
                Console.Error.WriteLine("Circle shape not found in the diagram.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}