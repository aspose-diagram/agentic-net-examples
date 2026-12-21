using System;
using System.IO;
using System.Collections.Generic;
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

            // Dictionary to map shape IDs to their custom connection points
            Dictionary<long, List<Connection>> shapeConnectionsMap = new Dictionary<long, List<Connection>>();

            // Iterate over all pages and shapes to prepare custom connection points
            foreach (Page page in diagram.Pages)
            {
                // Iterate shapes by index because Shapes collection uses int indexer
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];
                    long shapeId = shape.ID;

                    // Create a list to hold new connections for this shape
                    List<Connection> newConnections = new List<Connection>();

                    // Example: add a connection point at the center of the shape
                    Connection centerConn = new Connection();
                    // X coordinate formula: Width * 0.5
                    centerConn.X.Ufe.F = "Width*0.5";
                    // Y coordinate formula: Height * 0.5
                    centerConn.Y.Ufe.F = "Height*0.5";
                    newConnections.Add(centerConn);

                    // Example: add a connection point at the top middle
                    Connection topConn = new Connection();
                    topConn.X.Ufe.F = "Width*0.5";
                    topConn.Y.Ufe.F = "0";
                    newConnections.Add(topConn);

                    // Store the connections in the dictionary
                    shapeConnectionsMap[shapeId] = newConnections;
                }
            }

            // Batch update: add the prepared connection points to each shape
            foreach (Page page in diagram.Pages)
            {
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];
                    long shapeId = shape.ID;

                    if (shapeConnectionsMap.TryGetValue(shapeId, out List<Connection> connections))
                    {
                        foreach (Connection conn in connections)
                        {
                            // Add each connection point to the shape's Connections collection
                            shape.Connections.Add(conn);
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}