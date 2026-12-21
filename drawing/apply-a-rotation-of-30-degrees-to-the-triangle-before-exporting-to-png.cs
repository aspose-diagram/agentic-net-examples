using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PNG file
        string outputPath = "output.png";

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
                // Access the first page of the diagram
                Page page = diagram.Pages[0];

                // Define triangle vertices (in inches) and close the shape by repeating the first point
                double[] points = new double[] { 1, 1, 5, 1, 3, 4, 1, 1 };

                // Draw the triangle; DrawPolyline returns the shape ID
                long shapeId = page.DrawPolyline(points);

                // Retrieve the created triangle shape
                Shape triangle = page.Shapes.GetShape(shapeId);

                // Apply a rotation of 30 degrees to the triangle
                triangle.SetAngle(30);

                // Prepare PNG export options
                ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);

                // Save the diagram as a PNG image
                diagram.Save(outputPath, pngOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}