using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file, external image, and output file paths
        string inputPath = "input.vsdx";
        string imagePath = "image.png";
        string outputPath = "output.vsdx";

        // Verify that required input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Assume the triangle is on the first page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                var page = diagram.Pages[0];

                // Locate the triangle shape (by name containing "Triangle"); fallback to first shape
                Shape? triangleShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    if (!string.IsNullOrEmpty(shape.NameU) && shape.NameU.Contains("Triangle", StringComparison.OrdinalIgnoreCase))
                    {
                        triangleShape = shape;
                        break;
                    }
                }
                if (triangleShape == null && page.Shapes.Count > 0)
                {
                    triangleShape = page.Shapes[0];
                }

                if (triangleShape == null)
                {
                    Console.Error.WriteLine("No shape found to use as reference for the image.");
                    return;
                }

                // Retrieve triangle geometry to position the background image
                double pinX = triangleShape.XForm.PinX.Value;
                double pinY = triangleShape.XForm.PinY.Value;
                double width = triangleShape.XForm.Width.Value;
                double height = triangleShape.XForm.Height.Value;

                // Insert the external image as a shape behind the triangle
                using (FileStream imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    long imgShapeId = page.AddShape(pinX, pinY, width, height, imgStream);
                    Shape imgShape = page.Shapes.GetShape(imgShapeId);
                    // Send the image to back so the triangle appears on top
                    imgShape.SendToBack();
                }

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