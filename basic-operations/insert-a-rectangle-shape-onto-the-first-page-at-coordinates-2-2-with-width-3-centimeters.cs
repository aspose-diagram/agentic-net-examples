using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output file path
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram
            Diagram diagram = new Diagram();

            // Access the first page (index 0)
            Page page = diagram.Pages[0];

            // Convert 3 centimeters to inches (1 cm = 0.393700787 inches)
            double widthInches = 3.0 * 0.393700787;

            // Add a rectangle shape at (2,2) with the calculated width and height
            // The master name "Rectangle" is a built‑in shape
            long shapeId = page.AddShape(2.0, 2.0, widthInches, widthInches, "Rectangle", false);

            // Retrieve the shape object if further modifications are needed
            Shape rectangle = page.Shapes.GetShape(shapeId);

            // (Optional) Example: set the shape's fill color to light gray
            // rectangle.Fill.FillPattern.Value = 1; // Solid fill
            // rectangle.Fill.FillForegnd.Value = "#D3D3D3";

            // Save the diagram to VSDX format
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}