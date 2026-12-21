using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new blank diagram.
            using (Diagram diagram = new Diagram())
            {
                // Get the first page (default page is created automatically).
                Page page = diagram.Pages[0];

                // Add first rectangle shape.
                long rect1Id = page.AddShape(2.0, 5.0, 2.0, 1.0, "Rectangle", false);
                Shape rect1 = page.Shapes.GetShape(rect1Id);
                // Set text for the first rectangle.
                rect1.Text.Value.Clear();
                rect1.Text.Value.Add(new Txt("Rect 1"));

                // Add second rectangle shape.
                long rect2Id = page.AddShape(6.0, 5.0, 2.0, 1.0, "Rectangle", false);
                Shape rect2 = page.Shapes.GetShape(rect2Id);
                // Set text for the second rectangle.
                rect2.Text.Value.Clear();
                rect2.Text.Value.Add(new Txt("Rect 2"));

                // Add a dynamic connector shape.
                long connectorId = page.AddShape(0.0, 0.0, "Dynamic connector", false);
                Shape connector = page.Shapes.GetShape(connectorId);

                // Set the connector routing style to elbow (right-angle).
                connector.SetConnectorsType(ConnectorsTypeValue.RightAngle);

                // Connect the two rectangles via the connector.
                page.ConnectShapesViaConnector(
                    rect1Id,
                    ConnectionPointPlace.Right,
                    rect2Id,
                    ConnectionPointPlace.Left,
                    connectorId);

                // Save the diagram to the specified output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}