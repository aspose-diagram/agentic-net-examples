using System;
using System.IO;
using System.Xml;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Input XML data file
        string xmlPath = "data.xml";
        // Output Visio file
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {xmlPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Load the hierarchical XML
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlPath);

                // Use the active page for shape insertion
                Page page = diagram.ActivePage;

                // Process each top‑level XML node
                List<Shape> topLevelShapes = new List<Shape>();
                foreach (XmlNode node in xmlDoc.DocumentElement.ChildNodes)
                {
                    Shape shape = ProcessXmlNode(node, diagram, page);
                    if (shape != null)
                        topLevelShapes.Add(shape);
                }

                // Optionally group top‑level shapes together
                if (topLevelShapes.Count > 1)
                {
                    Shape overallGroup = page.Shapes.Group(topLevelShapes.ToArray());
                    overallGroup.Name = "RootGroup";
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Recursively creates shapes/groups based on XML hierarchy
    static Shape ProcessXmlNode(XmlNode node, Diagram diagram, Page page)
    {
        // Handle a grouping element
        if (node.Name.Equals("Group", StringComparison.OrdinalIgnoreCase))
        {
            List<Shape> childShapes = new List<Shape>();
            foreach (XmlNode child in node.ChildNodes)
            {
                Shape childShape = ProcessXmlNode(child, diagram, page);
                if (childShape != null)
                    childShapes.Add(childShape);
            }

            if (childShapes.Count == 0)
                return null;

            // Create a group from the collected child shapes
            Shape groupShape = page.Shapes.Group(childShapes.ToArray());

            // Assign a name to the group if provided
            XmlAttribute nameAttr = node.Attributes["name"];
            if (nameAttr != null)
                groupShape.Name = nameAttr.Value;

            return groupShape;
        }
        // Handle an individual item element
        else if (node.Name.Equals("Item", StringComparison.OrdinalIgnoreCase))
        {
            // Default coordinates
            double x = 1.0;
            double y = 1.0;

            // Parse optional position attributes
            XmlAttribute xAttr = node.Attributes["x"];
            XmlAttribute yAttr = node.Attributes["y"];
            if (xAttr != null)
                double.TryParse(xAttr.Value, out x);
            if (yAttr != null)
                double.TryParse(yAttr.Value, out y);

            // Add a rectangle shape at the specified location
            long shapeId = page.AddShape(x, y, "Rectangle", false);
            Shape shape = page.Shapes.GetShape(shapeId);

            // Assign name and text if provided
            XmlAttribute nameAttr = node.Attributes["name"];
            if (nameAttr != null)
            {
                shape.Name = nameAttr.Value;
                // Clear existing text and add new text run
                shape.Text.Value.Clear();
                shape.Text.Value.Add(new Txt(nameAttr.Value));
            }

            return shape;
        }
        // Unrecognized node type – ignore
        else
        {
            return null;
        }
    }
}