using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Define the output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            Diagram diagram = new Diagram();

            // Get the active page where shapes will be added.
            Page page = diagram.ActivePage;

            // Add a rectangle shape that will serve as the gluing-enabled shape.
            long rectShapeId = page.AddShape(2.0, 2.0, "Rectangle", false);
            Shape rectShape = page.Shapes.GetShape(rectShapeId);

            // Add a second rectangle shape to serve as the target for the connector.
            long targetShapeId = page.AddShape(5.0, 5.0, "Rectangle", false);
            Shape targetShape = page.Shapes.GetShape(targetShapeId);

            // Add a dynamic connector shape.
            long connectorId = page.AddShape(0.0, 0.0, "Dynamic connector", false);
            Shape connectorShape = page.Shapes.GetShape(connectorId);

            // Connect the two rectangles via the connector.
            page.ConnectShapesViaConnector(
                rectShapeId,
                ConnectionPointPlace.Center,
                targetShapeId,
                ConnectionPointPlace.Center,
                connectorId);

            // Verify that the connector is glued to the first rectangle.
            long[] gluedConnectorIds = rectShape.GluedShapes(GluedShapesFlags.GluedShapesAll1D, null, null);
            bool isGlued = false;
            if (gluedConnectorIds != null)
            {
                foreach (long id in gluedConnectorIds)
                {
                    if (id == connectorId)
                    {
                        isGlued = true;
                        break;
                    }
                }
            }

            if (isGlued)
            {
                Console.WriteLine("Connector successfully attached to the gluing-enabled shape.");
            }
            else
            {
                Console.Error.WriteLine("Failed to attach connector to the shape.");
                throw new Exception("Connector attachment verification failed.");
            }

            // Save the resulting diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}