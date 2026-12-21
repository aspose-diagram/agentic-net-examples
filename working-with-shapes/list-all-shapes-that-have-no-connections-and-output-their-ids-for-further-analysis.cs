using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Retrieve connected shapes (both incoming and outgoing)
                    long[] connected = shape.ConnectedShapes(ConnectedShapesFlags.ConnectedShapesAllNodes, null);

                    // Retrieve glued connector shapes
                    long[] glued = shape.GluedShapes(GluedShapesFlags.GluedShapesAll1D, null, null);

                    // If there are no connections and no glued connectors, output the shape ID
                    bool hasNoConnected = connected == null || connected.Length == 0;
                    bool hasNoGlued = glued == null || glued.Length == 0;

                    if (hasNoConnected && hasNoGlued)
                    {
                        Console.WriteLine($"Shape ID: {shape.ID}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}