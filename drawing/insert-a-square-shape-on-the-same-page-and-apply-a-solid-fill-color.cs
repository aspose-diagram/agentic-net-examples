using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path
        string outputPath = "output.vsdx";

        try
        {
            // Create a new blank diagram
            Diagram diagram = new Diagram();

            // Access the first page of the diagram
            Page page = diagram.Pages[0];

            // Draw a square (rectangle with equal width and height) on the page
            // Parameters: pinX, pinY, width, height
            long squareShapeId = page.DrawRectangle(1.0, 1.0, 2.0, 2.0);

            // Retrieve the shape object using the returned ID
            Shape squareShape = page.Shapes.GetShape(squareShapeId);

            // Apply a solid fill pattern
            squareShape.Fill.FillPattern.Value = 1; // Solid fill

            // Set the fill foreground color (hex format)
            squareShape.Fill.FillForegnd.Value = "#FF0000"; // Red color

            // Save the modified diagram to a VSDX file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}