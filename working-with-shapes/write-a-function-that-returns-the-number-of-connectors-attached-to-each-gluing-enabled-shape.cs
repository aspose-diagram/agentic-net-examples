using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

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
                // Get connector counts for each gluing‑enabled shape
                Dictionary<long, int> shapeConnectorCounts = GetGluedConnectorCounts(diagram);

                // Output the results
                foreach (KeyValuePair<long, int> kvp in shapeConnectorCounts)
                {
                    Console.WriteLine($"Shape ID {kvp.Key} has {kvp.Value} glued connector(s).");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    /// <summary>
    /// Returns a dictionary mapping shape IDs (gluing‑enabled only) to the number of distinct 1‑D connectors glued to them.
    /// </summary>
    static Dictionary<long, int> GetGluedConnectorCounts(Diagram diagram)
    {
        var result = new Dictionary<long, int>();

        // Iterate through all pages
        foreach (Page page in diagram.Pages)
        {
            // Iterate through all shapes on the page
            foreach (Shape shape in page.Shapes)
            {
                // Consider only shapes that allow dynamic gluing
                if (shape.Misc != null && shape.Misc.GlueType != null &&
                    shape.Misc.GlueType.Value == GlueTypeValue.AllowDynamicGlue)
                {
                    // Retrieve all glued 1‑D connector IDs
                    long[] gluedIds = shape.GluedShapes(GluedShapesFlags.GluedShapesAll1D, null, null);

                    // Count distinct connectors (the API already returns distinct IDs)
                    int count = gluedIds != null ? gluedIds.Length : 0;

                    result[shape.ID] = count;
                }
            }
        }

        return result;
    }
}