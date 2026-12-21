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

            // Work with the first page
            Page page = diagram.Pages[0];

            // Find two non‑connector shapes (OneD == false)
            Shape shape1 = null;
            Shape shape2 = null;
            foreach (Shape s in page.Shapes)
            {
                if (s.OneD) continue; // skip connectors
                if (shape1 == null)
                    shape1 = s;
                else if (shape2 == null)
                {
                    shape2 = s;
                    break;
                }
            }

            // If less than two shapes are found, abort
            if (shape1 == null || shape2 == null)
            {
                Console.Error.WriteLine("The diagram does not contain at least two non‑connector shapes.");
                return;
            }

            // Add a dynamic connector shape to the page
            long connectorId = page.AddShape(0, 0, 0, 0, "Dynamic connector", false);
            Shape connector = page.Shapes.GetShape(connectorId);

            // Determine nearest connection points based on shape centers
            double x1 = shape1.XForm.PinX.Value;
            double y1 = shape1.XForm.PinY.Value;
            double x2 = shape2.XForm.PinX.Value;
            double y2 = shape2.XForm.PinY.Value;

            double dx = x2 - x1;
            double dy = y2 - y1;

            ConnectionPointPlace placeFrom;
            ConnectionPointPlace placeTo;

            // Choose dominant direction (horizontal vs vertical)
            if (Math.Abs(dx) > Math.Abs(dy))
            {
                // Horizontal connection is closer
                if (dx > 0)
                {
                    placeFrom = ConnectionPointPlace.Right;
                    placeTo = ConnectionPointPlace.Left;
                }
                else
                {
                    placeFrom = ConnectionPointPlace.Left;
                    placeTo = ConnectionPointPlace.Right;
                }
            }
            else
            {
                // Vertical connection is closer
                if (dy > 0)
                {
                    placeFrom = ConnectionPointPlace.Bottom;
                    placeTo = ConnectionPointPlace.Top;
                }
                else
                {
                    placeFrom = ConnectionPointPlace.Top;
                    placeTo = ConnectionPointPlace.Bottom;
                }
            }

            // Connect the two shapes via the newly created connector
            page.ConnectShapesViaConnector(shape1.ID, placeFrom, shape2.ID, placeTo, connectorId);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}