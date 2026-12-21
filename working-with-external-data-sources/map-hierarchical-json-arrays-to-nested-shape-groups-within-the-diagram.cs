using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Saving;

class Program
{
    // Model representing a node in the hierarchical JSON.
    class Node
    {
        public string Name { get; set; }
        public List<Node> Children { get; set; }
    }

    static void Main(string[] args)
    {
        // Input JSON file containing hierarchical data.
        string jsonPath = "input.json";
        // Stencil file that provides shape masters.
        string stencilPath = "basic.vssx";
        // Output Visio diagram.
        string outputPath = "output.vsdx";

        // Guard against missing input files.
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {jsonPath}");
            return;
        }
        if (!File.Exists(stencilPath))
        {
            Console.Error.WriteLine($"Stencil file does not exist: {stencilPath}");
            return;
        }

        // Load hierarchical data from JSON.
        Node rootNode;
        try
        {
            string jsonContent = File.ReadAllText(jsonPath);
            rootNode = JsonSerializer.Deserialize<Node>(jsonContent);
            if (rootNode == null)
            {
                Console.Error.WriteLine("Failed to deserialize JSON.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading JSON: {ex.Message}");
            return;
        }

        // Create a new diagram inside a using block.
        try
        {
            using (Diagram diagram = new Diagram())
            {
                // Load the master shape (Rectangle) from the stencil.
                try
                {
                    diagram.AddMaster(stencilPath, "Rectangle");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error adding master from stencil: {ex.Message}");
                    return;
                }

                // Get the active page where shapes will be placed.
                Page page = diagram.ActivePage;

                // Recursive method to add shapes and group them according to hierarchy.
                Shape AddNodeRecursive(Node node, Page pg, double posX, double posY, double offsetX, double offsetY)
                {
                    // Add a shape for the current node.
                    long parentId;
                    try
                    {
                        parentId = pg.AddShape(posX, posY, "Rectangle", false);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error adding shape for node '{node.Name}': {ex.Message}");
                        return null;
                    }

                    Shape parentShape = pg.Shapes.GetShape(parentId);
                    // Set the shape's text to the node name.
                    try
                    {
                        parentShape.Text.Value.Clear();
                        parentShape.Text.Value.Add(new Txt(node.Name ?? string.Empty));
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error setting text for node '{node.Name}': {ex.Message}");
                    }

                    // Collect shapes that will belong to this group (parent + children).
                    List<Shape> groupMembers = new List<Shape> { parentShape };

                    // If the node has children, process them recursively.
                    if (node.Children != null && node.Children.Count > 0)
                    {
                        double childStartX = posX - ((node.Children.Count - 1) * offsetX) / 2.0;
                        double childY = posY + offsetY;
                        double childX = childStartX;

                        foreach (Node child in node.Children)
                        {
                            // Recursively add child node and obtain its shape (or group shape).
                            Shape childShape = AddNodeRecursive(child, pg, childX, childY, offsetX, offsetY);
                            if (childShape != null)
                            {
                                groupMembers.Add(childShape);
                            }

                            // Move to next child position.
                            childX += offsetX;
                        }
                    }

                    // If there are multiple shapes, group them.
                    if (groupMembers.Count > 1)
                    {
                        try
                        {
                            Shape groupShape = pg.Shapes.Group(groupMembers.ToArray());
                            return groupShape;
                        }
                        catch (Exception ex)
                        {
                            Console.Error.WriteLine($"Error grouping shapes for node '{node.Name}': {ex.Message}");
                            return parentShape; // Fallback to returning the parent shape.
                        }
                    }
                    else
                    {
                        // No children, return the single shape.
                        return parentShape;
                    }
                }

                // Starting coordinates and offsets for layout.
                double startX = 5.0;
                double startY = 5.0;
                double offsetX = 3.0;
                double offsetY = 2.5;

                // Build the diagram hierarchy.
                try
                {
                    AddNodeRecursive(rootNode, page, startX, startY, offsetX, offsetY);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error during diagram construction: {ex.Message}");
                    return;
                }

                // Save the resulting diagram.
                try
                {
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}