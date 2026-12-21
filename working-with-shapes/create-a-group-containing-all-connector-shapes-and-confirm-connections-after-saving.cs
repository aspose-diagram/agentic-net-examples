using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Collect all connector shapes (1‑D shapes) that are not deleted
                    List<Shape> connectorShapes = new List<Shape>();
                    foreach (Shape shape in page.Shapes)
                    {
                        // shape.OneD is a native bool indicating a connector
                        if (shape.OneD && shape.Del == BOOL.False)
                        {
                            connectorShapes.Add(shape);
                        }
                    }

                    // Group the connector shapes together if any were found
                    if (connectorShapes.Count > 0)
                    {
                        page.Shapes.Group(connectorShapes.ToArray());
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            // Reload the saved diagram to confirm that connections are preserved
            using (Diagram savedDiagram = new Diagram(outputPath))
            {
                foreach (Page page in savedDiagram.Pages)
                {
                    // Build a set of shape IDs that participate in at least one connection
                    HashSet<long> connectedShapeIds = new HashSet<long>();
                    foreach (Connect connect in page.Connects)
                    {
                        connectedShapeIds.Add(connect.FromSheet);
                        connectedShapeIds.Add(connect.ToSheet);
                    }

                    // Verify each connector shape is present in the connection set
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.OneD && shape.Del == BOOL.False)
                        {
                            if (!connectedShapeIds.Contains(shape.ID))
                            {
                                throw new Exception($"Connector shape ID {shape.ID} has no connections after saving.");
                            }
                        }
                    }
                }

                Console.WriteLine("All connector shapes are grouped and connections are preserved after saving.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}