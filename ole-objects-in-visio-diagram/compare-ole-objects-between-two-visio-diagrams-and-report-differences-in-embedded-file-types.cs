using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio files
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Guard against missing input files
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
            // Load the first diagram inside a using block
            using (Diagram diagram1 = new Diagram(inputPath))
            {
                // Load the second diagram inside a using block
                using (Diagram diagram2 = new Diagram(secondPath))
                {
                    // Extract OLE object information from both diagrams
                    var oleMap1 = ExtractOleObjects(diagram1);
                    var oleMap2 = ExtractOleObjects(diagram2);

                    // Build a set of all keys (pageIndex, shapeId) present in either diagram
                    var allKeys = new HashSet<(int pageIndex, long shapeId)>(oleMap1.Keys);
                    allKeys.UnionWith(oleMap2.Keys);

                    // Report differences
                    foreach (var key in allKeys)
                    {
                        bool inFirst = oleMap1.TryGetValue(key, out string source1);
                        bool inSecond = oleMap2.TryGetValue(key, out string source2);

                        if (inFirst && !inSecond)
                        {
                            Console.WriteLine($"OLE object on Page {key.pageIndex + 1}, Shape ID {key.shapeId} exists only in first diagram. Type: {source1}");
                        }
                        else if (!inFirst && inSecond)
                        {
                            Console.WriteLine($"OLE object on Page {key.pageIndex + 1}, Shape ID {key.shapeId} exists only in second diagram. Type: {source2}");
                        }
                        else if (inFirst && inSecond && !string.Equals(source1, source2, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine($"OLE object on Page {key.pageIndex + 1}, Shape ID {key.shapeId} differs between diagrams. First: {source1}, Second: {source2}");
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

    // Helper method to extract OLE objects from a diagram
    private static Dictionary<(int pageIndex, long shapeId), string> ExtractOleObjects(Diagram diagram)
    {
        var result = new Dictionary<(int pageIndex, long shapeId), string>();

        // Iterate through all pages
        for (int p = 0; p < diagram.Pages.Count; p++)
        {
            Page page = diagram.Pages[p];

            // Iterate through all shapes on the page
            foreach (Shape shape in page.Shapes)
            {
                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // Identify OLE (foreign) shapes with embedded object data
                if (shape.ForeignData != null &&
                    shape.ForeignData.ObjectData != null &&
                    shape.ForeignData.ObjectData.Length > 0)
                {
                    // Use the full source name (may contain file extension) as the type indicator
                    string source = shape.ForeignData.ObjectSourceFullName ?? "Unknown";

                    var key = (pageIndex: p, shapeId: shape.ID);
                    result[key] = source;
                }
            }
        }

        return result;
    }
}