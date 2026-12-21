using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram files
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load first diagram
            using (Diagram diagram1 = new Diagram(inputPath))
            {
                // Load second diagram
                using (Diagram diagram2 = new Diagram(secondPath))
                {
                    // Extract connector jump styles from both diagrams
                    Dictionary<long, ConLineJumpStyleValue> jumps1 = ExtractConnectorJumpStyles(diagram1);
                    Dictionary<long, ConLineJumpStyleValue> jumps2 = ExtractConnectorJumpStyles(diagram2);

                    // Compare common connector shapes
                    foreach (KeyValuePair<long, ConLineJumpStyleValue> kvp in jumps1)
                    {
                        long shapeId = kvp.Key;
                        ConLineJumpStyleValue style1 = kvp.Value;

                        if (jumps2.TryGetValue(shapeId, out ConLineJumpStyleValue style2))
                        {
                            if (style1 != style2)
                            {
                                Console.WriteLine($"Shape ID {shapeId}: Jump style differs. First diagram = {style1}, Second diagram = {style2}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Shape ID {shapeId}: Present in first diagram but missing in second diagram.");
                        }
                    }

                    // Detect connector shapes present only in the second diagram
                    foreach (long shapeId in jumps2.Keys)
                    {
                        if (!jumps1.ContainsKey(shapeId))
                        {
                            Console.WriteLine($"Shape ID {shapeId}: Present in second diagram but missing in first diagram.");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }

    // Extracts line jump styles for all connector (1‑D) shapes in a diagram
    private static Dictionary<long, ConLineJumpStyleValue> ExtractConnectorJumpStyles(Diagram diagram)
    {
        var result = new Dictionary<long, ConLineJumpStyleValue>();

        // Iterate over all pages
        for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
        {
            Page page = diagram.Pages[pageIndex];

            // Iterate over all shapes on the page
            for (int shapeIndex = 0; shapeIndex < page.Shapes.Count; shapeIndex++)
            {
                Shape shape = page.Shapes[shapeIndex];

                // Identify 1‑D connector shapes using the native bool property
                if (shape.OneD)
                {
                    // Retrieve the connector's line jump style
                    ConLineJumpStyleValue jumpStyle = shape.Layout.ConLineJumpStyle.Value;
                    result[shape.ID] = jumpStyle;
                }
            }
        }

        return result;
    }
}