using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and image to insert
        string inputPath = "input.vsdx";
        string imagePath = "image.png";
        string outputPath = "output.vsdx";

        // Verify input files exist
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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page of the diagram
                Page page = diagram.Pages[0];

                // Insert the image as a shape
                long imageShapeId;
                using (FileStream imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    // Parameters: pinX, pinY, width, height, stream
                    imageShapeId = page.AddShape(2.0, 2.0, 4.0, 3.0, imgStream);
                }

                // Draw a triangle using a polyline (closed by repeating the first point)
                double[] trianglePoints = new double[]
                {
                    5.0, 5.0,   // Point 1
                    7.0, 5.0,   // Point 2
                    6.0, 7.0,   // Point 3
                    5.0, 5.0    // Close the shape
                };
                long triangleShapeId = page.DrawPolyline(trianglePoints);

                // Retrieve the created shapes
                Shape imageShape = page.Shapes.GetShape(imageShapeId);
                Shape triangleShape = page.Shapes.GetShape(triangleShapeId);

                // Group the triangle and the image together
                page.Shapes.Group(new Shape[] { triangleShape, imageShape });

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}