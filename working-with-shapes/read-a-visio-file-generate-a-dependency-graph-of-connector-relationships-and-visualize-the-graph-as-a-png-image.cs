using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output PNG image path for the dependency graph
        string outputPath = "output.png";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Dictionaries to store node names and IDs
                var nodeIdToName = new Dictionary<long, string>();
                var nodeIds = new List<long>();
                var edges = new List<(long fromId, long toId)>();

                // Iterate through all pages to collect nodes and connector relationships
                foreach (Page page in sourceDiagram.Pages)
                {
                    // Identify non‑connector shapes (nodes)
                    foreach (Shape shape in page.Shapes)
                    {
                        if (!shape.OneD) // shape.OneD is a native bool
                        {
                            // Retrieve shape text; if empty, use a generated name
                            string name = shape.Text.Value.ToString();
                            if (string.IsNullOrWhiteSpace(name))
                            {
                                name = $"Shape_{shape.ID}";
                            }
                            nodeIdToName[shape.ID] = name;
                            nodeIds.Add(shape.ID);
                        }
                    }

                    // Identify connector relationships via the Connect collection
                    foreach (Connect conn in page.Connects)
                    {
                        long fromId = conn.FromSheet;
                        long toId = conn.ToSheet;

                        // Keep only connections between node shapes
                        if (nodeIdToName.ContainsKey(fromId) && nodeIdToName.ContainsKey(toId))
                        {
                            edges.Add((fromId, toId));
                        }
                    }
                }

                // Create a new diagram to visualize the dependency graph
                using (Diagram graphDiagram = new Diagram())
                {
                    // Add a single page for the graph
                    Page graphPage = new Page();
                    graphDiagram.Pages.Add(graphPage);

                    // Simple grid layout parameters
                    int columns = (int)Math.Ceiling(Math.Sqrt(nodeIds.Count));
                    int rows = (int)Math.Ceiling((double)nodeIds.Count / columns);
                    double cellWidth = 2.0;   // inches
                    double cellHeight = 1.0;  // inches
                    double startX = 1.0;
                    double startY = 1.0;
                    double hSpacing = 0.5;
                    double vSpacing = 0.5;

                    // Map original node IDs to new shape IDs in the graph diagram
                    var nodeIdToGraphShapeId = new Dictionary<long, long>();

                    // Add node shapes (rectangles) to the graph diagram
                    for (int i = 0; i < nodeIds.Count; i++)
                    {
                        long originalId = nodeIds[i];
                        int col = i % columns;
                        int row = i / columns;

                        double pinX = startX + col * (cellWidth + hSpacing);
                        double pinY = startY + row * (cellHeight + vSpacing);
                        double width = cellWidth;
                        double height = cellHeight;

                        // Add a rectangle shape; the last argument is a bool (isCalculate)
                        long shapeId = graphPage.AddShape(pinX, pinY, width, height, "Rectangle", false);
                        Shape nodeShape = graphPage.Shapes.GetShape(shapeId);

                        // Set the shape's text (clear existing runs then add new Txt)
                        nodeShape.Text.Value.Clear();
                        nodeShape.Text.Value.Add(new Txt(nodeIdToName[originalId]));

                        nodeIdToGraphShapeId[originalId] = shapeId;
                    }

                    // Add connector shapes for each edge
                    foreach (var edge in edges)
                    {
                        long fromOriginal = edge.fromId;
                        long toOriginal = edge.toId;

                        if (!nodeIdToGraphShapeId.ContainsKey(fromOriginal) ||
                            !nodeIdToGraphShapeId.ContainsKey(toOriginal))
                        {
                            continue;
                        }

                        long fromShapeId = nodeIdToGraphShapeId[fromOriginal];
                        long toShapeId = nodeIdToGraphShapeId[toOriginal];

                        // Add a dynamic connector (zero size)
                        long connectorId = graphPage.AddShape(0, 0, 0, 0, "Dynamic connector", false);

                        // Connect the two node shapes via the connector
                        graphPage.ConnectShapesViaConnector(
                            fromShapeId,
                            ConnectionPointPlace.Bottom,
                            toShapeId,
                            ConnectionPointPlace.Top,
                            connectorId);
                    }

                    // Export the graph diagram to PNG
                    ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                    graphDiagram.Save(outputPath, pngOptions);
                }
            }

            Console.WriteLine($"Dependency graph image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}