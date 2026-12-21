using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the generated diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new blank diagram
            Diagram diagram = new Diagram();

            // Get the first (default) page
            Page page = diagram.Pages[0];

            // Add first rectangle shape
            long rect1Id = page.AddShape(1.0, 5.0, "Rectangle", false);
            Shape rect1 = page.Shapes.GetShape(rect1Id);
            // Optionally set size
            rect1.XForm.Width.Value = 2.0;
            rect1.XForm.Height.Value = 1.0;

            // Add second rectangle shape
            long rect2Id = page.AddShape(5.0, 5.0, "Rectangle", false);
            Shape rect2 = page.Shapes.GetShape(rect2Id);
            rect2.XForm.Width.Value = 2.0;
            rect2.XForm.Height.Value = 1.0;

            // Add a dynamic connector shape
            long connectorId = page.AddShape(0, 0, "Dynamic connector", false);
            Shape connector = page.Shapes.GetShape(connectorId);

            // Set the connector line style to dashed pattern
            connector.Line.LinePattern.Value = LinePatternValue.Dash;

            // Connect the two rectangles via the connector
            page.ConnectShapesViaConnector(
                rect1Id,
                ConnectionPointPlace.Right,
                rect2Id,
                ConnectionPointPlace.Left,
                connectorId);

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