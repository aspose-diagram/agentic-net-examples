using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output file path
        string outputPath = "output.vsdx";

        // Desired circle parameters in centimeters
        double centerXcm = 5.0;      // X coordinate of the circle center
        double centerYcm = 3.0;      // Y coordinate of the circle center
        double diameterCm = 2.0;    // Diameter of the circle

        // Conversion factor from centimeters to inches (Aspose.Diagram uses inches)
        const double cmToInch = 0.393700787;

        // Convert measurements to inches
        double centerXinch = centerXcm * cmToInch;
        double centerYinch = centerYcm * cmToInch;
        double diameterInch = diameterCm * cmToInch;

        try
        {
            // Create a new empty diagram
            Diagram diagram = new Diagram();

            // Ensure there is at least one page; use the first page
            Page page = diagram.Pages[0];

            // Draw a circle (ellipse with equal width and height) at the specified position
            long shapeId = page.DrawEllipse(centerXinch, centerYinch, diameterInch, diameterInch);

            // Retrieve the created shape for any further customization (optional)
            Shape circle = page.Shapes.GetShape(shapeId);
            // Example: set the line color to black and fill color to light gray
            circle.Line.LineColor.Value = "#000000";
            circle.Fill.FillForegnd.Value = "#D3D3D3";

            // Save the diagram to a VSDX file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}