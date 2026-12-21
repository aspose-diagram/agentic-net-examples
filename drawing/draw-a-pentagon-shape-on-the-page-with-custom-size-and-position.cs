using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Output Visio file path
        string outputPath = "output.vsdx";

        try
        {
            // Create a new blank diagram
            Diagram diagram = new Diagram();

            // Access the first page of the diagram
            Page page = diagram.Pages[0];

            // Define custom position (PinX, PinY) and size (Width, Height) for the pentagon
            double pinX = 5.0;   // horizontal position
            double pinY = 5.0;   // vertical position
            double width = 3.0;  // width of the bounding box
            double height = 3.0; // height of the bounding box

            // Define the five points of a pentagon relative to the bounding box
            PointF[] pentagonPoints = new PointF[]
            {
                new PointF(0.0f, 0.0f),
                new PointF(1.0f, 0.0f),
                new PointF(1.5f, 1.0f),
                new PointF(0.5f, 1.5f),
                new PointF(-0.5f, 1.0f)
            };

            // Draw the pentagon shape on the page
            long shapeId = page.DrawPolyline(pinX, pinY, width, height, pentagonPoints);

            // Retrieve the created shape (optional, shown for completeness)
            Shape pentagonShape = page.Shapes.GetShape(shapeId);

            // Save the diagram to a VSDX file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}