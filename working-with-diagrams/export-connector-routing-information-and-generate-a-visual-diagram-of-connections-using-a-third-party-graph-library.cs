using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the original diagram.
        string inputPath = "input.vsdx";
        // Output Visio file that will contain the visualized connections.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram.
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Map original shape IDs to new shape IDs in the visual diagram.
                Dictionary<long, long> shapeIdMap = new Dictionary<long, long>();
                // Collect all connector information.
                List<Connect> connections = new List<Connect>();

                // Iterate all pages to gather connections and unique shape IDs.
                foreach (Page srcPage in sourceDiagram.Pages)
                {
                    foreach (Connect conn in srcPage.Connects)
                    {
                        connections.Add(conn);
                        if (!shapeIdMap.ContainsKey(conn.FromSheet))
                            shapeIdMap[conn.FromSheet] = 0;
                        if (!shapeIdMap.ContainsKey(conn.ToSheet))
                            shapeIdMap[conn.ToSheet] = 0;
                    }
                }

                // Create a new diagram to visualize the connections.
                using (Diagram visualDiagram = new Diagram())
                {
                    // Add a blank page.
                    visualDiagram.Pages.Add(new Page());
                    Page visualPage = visualDiagram.Pages[0];

                    // Simple grid layout parameters.
                    int columns = (int)Math.Ceiling(Math.Sqrt(shapeIdMap.Count));
                    double startX = 2.0;
                    double startY = 2.0;
                    double offsetX = 4.0;
                    double offsetY = 3.0;
                    int index = 0;

                    // Add a rectangle shape for each unique original shape.
                    foreach (long originalShapeId in new List<long>(shapeIdMap.Keys))
                    {
                        // Add a rectangle master shape.
                        long newShapeId = visualPage.AddShape(0, 0, "Rectangle", false);
                        Shape newShape = visualPage.Shapes.GetShape(newShapeId);

                        // Position the shape in a grid.
                        int col = index % columns;
                        int row = index / columns;
                        double pinX = startX + col * offsetX;
                        double pinY = startY + row * offsetY;
                        newShape.XForm.PinX.Value = pinX;
                        newShape.XForm.PinY.Value = pinY;

                        // Retrieve the original shape's name (if available) and set as text.
                        Shape? origShape = null;
                        foreach (Page srcPage in sourceDiagram.Pages)
                        {
                            origShape = srcPage.Shapes.GetShape(originalShapeId);
                            if (origShape != null) break;
                        }
                        if (origShape != null && !string.IsNullOrEmpty(origShape.NameU))
                        {
                            // Clear existing text and add the shape name.
                            newShape.Text.Value.Clear();
                            newShape.Text.Value.Add(new Txt(origShape.NameU));
                        }

                        // Store mapping from original ID to new shape ID.
                        shapeIdMap[originalShapeId] = newShapeId;
                        index++;
                    }

                    // Add connectors based on the collected connections.
                    foreach (Connect conn in connections)
                    {
                        // Create a dynamic connector.
                        long connectorId = visualPage.AddShape(0, 0, "Dynamic connector", false);
                        Shape connectorShape = visualPage.Shapes.GetShape(connectorId);

                        // Set right‑angle routing style.
                        connectorShape.Layout.ShapeRouteStyle.Value = ShapeRouteStyleValue.RightAngle;

                        // Retrieve mapped shape IDs.
                        long fromId = shapeIdMap[conn.FromSheet];
                        long toId = shapeIdMap[conn.ToSheet];

                        // Connect the shapes using default connection points.
                        visualPage.ConnectShapesViaConnector(
                            fromId,
                            ConnectionPointPlace.Bottom,
                            toId,
                            ConnectionPointPlace.Top,
                            connectorId);
                    }

                    // Save the visual diagram.
                    visualDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                }

                // Export connector routing information to console.
                Console.WriteLine("Connector Routing Information:");
                foreach (Connect conn in connections)
                {
                    Console.WriteLine($"From Shape ID: {conn.FromSheet} -> To Shape ID: {conn.ToSheet}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
