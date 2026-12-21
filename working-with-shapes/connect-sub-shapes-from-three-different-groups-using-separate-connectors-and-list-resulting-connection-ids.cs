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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Work with the first page
                Page page = diagram.Pages[0];

                // Collect group shapes (need at least three)
                var groupShapes = new System.Collections.Generic.List<Shape>();
                foreach (Shape shape in page.Shapes)
                {
                    // Identify group shapes by TypeValue.Group
                    if (shape.Type == TypeValue.Group)
                    {
                        groupShapes.Add(shape);
                    }
                }

                if (groupShapes.Count < 3)
                {
                    Console.Error.WriteLine("The diagram must contain at least three groups.");
                    return;
                }

                // Retrieve the first sub‑shape from each of the first three groups
                long[] subShapeIds = new long[3];
                for (int i = 0; i < 3; i++)
                {
                    Shape group = groupShapes[i];
                    if (group.Shapes.Count == 0)
                    {
                        Console.Error.WriteLine($"Group {i + 1} does not contain any sub‑shapes.");
                        return;
                    }
                    // Get the first child shape inside the group
                    Shape child = group.Shapes[0];
                    subShapeIds[i] = child.ID;
                }

                // Create three separate dynamic connectors and connect the sub‑shapes
                // Connection pattern: 1→2, 2→3, 3→1
                for (int i = 0; i < 3; i++)
                {
                    // Add a dynamic connector shape (isCalculate = false)
                    long connectorId = page.AddShape(0, 0, "Dynamic connector", false);
                    Shape connector = page.Shapes.GetShape(connectorId);
                    // Set a straight line routing for the connector
                    connector.SetConnectorsType(ConnectorsTypeValue.StraightLines);

                    // Determine source and target shape IDs
                    long fromId = subShapeIds[i];
                    long toId = subShapeIds[(i + 1) % 3];

                    // Connect using bottom of source to top of target (arbitrary choice)
                    page.ConnectShapesViaConnector(
                        fromId,
                        ConnectionPointPlace.Bottom,
                        toId,
                        ConnectionPointPlace.Top,
                        connectorId);
                }

                // List resulting connection IDs (FromSheet → ToSheet)
                Console.WriteLine("Resulting connections:");
                foreach (Connect conn in page.Connects)
                {
                    Console.WriteLine($"FromSheet: {conn.FromSheet}, ToSheet: {conn.ToSheet}");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}