using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output file for the created diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram
            Diagram diagram = new Diagram();

            // Define the default master name to be used for new shapes
            string defaultMasterName = "Rectangle";

            // Add a shape using the default master name on page index 0
            long shapeId = diagram.AddShape(2.0, 2.0, defaultMasterName, 0);

            // Retrieve the newly added shape for further customization
            Shape shape = diagram.Pages[0].Shapes.GetShape(shapeId);
            shape.Name = "MyRectangle";

            // Set line weight (in inches)
            shape.Line.LineWeight.Value = 0.02;

            // Set fill foreground color using a hex string
            shape.Fill.FillForegnd.Value = "#FFCC00";

            // Save the diagram to a VSDX file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}