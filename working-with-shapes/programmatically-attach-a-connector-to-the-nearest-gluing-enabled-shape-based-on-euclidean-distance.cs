using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Variables to hold the connector and the nearest shape
            long connectorId = -1;
            Shape connectorShape = null;
            long nearestShapeId = -1;
            double minDistance = double.MaxValue;

            // Iterate through pages to find an existing connector (OneD shape)
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.OneD) // This is a connector
                    {
                        connectorId = shape.ID;
                        connectorShape = shape;
                        break;
                    }
                }
                if (connectorId != -1)
                    break;
            }

            // If no connector exists, create a new dynamic connector on the first page
            if (connectorId == -1)
            {
                Page firstPage = diagram.Pages[0];
                // Add a dynamic connector at origin (pinX, pinY = 0,0). Width/Height are ignored for connectors.
                connectorId = firstPage.AddShape(0, 0, 0, 0, "Dynamic connector", false);
                connectorShape = firstPage.Shapes.GetShape(connectorId);
            }

            // Ensure we have a valid connector shape
            if (connectorShape == null)
            {
                Console.Error.WriteLine("Failed to obtain or create a connector shape.");
                return;
            }

            // Determine the nearest gluing-enabled shape (non-connector) based on Euclidean distance
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip connectors
                    if (shape.OneD)
                        continue;

                    // Ensure the shape has valid geometry (PinX/PinY)
                    if (shape.XForm == null)
                        continue;

                    // Calculate Euclidean distance between shape center and connector center
                    double dx = shape.XForm.PinX.Value - connectorShape.XForm.PinX.Value;
                    double dy = shape.XForm.PinY.Value - connectorShape.XForm.PinY.Value;
                    double distance = Math.Sqrt(dx * dx + dy * dy);

                    // Update nearest shape if this one is closer
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestShapeId = shape.ID;
                    }
                }
            }

            // If a nearest shape was found, glue the connector to it
            if (nearestShapeId != -1)
            {
                // Use the first page for gluing (connector and target are on the same page)
                Page targetPage = diagram.Pages[0];
                // Glue the connector's start point to the center of the nearest shape
                targetPage.GlueShapes(connectorId, ConnectionPointPlace.Center, nearestShapeId);
            }
            else
            {
                Console.Error.WriteLine("No suitable target shape found for gluing.");
                return;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}