using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Maximum number of connectors allowed to be glued to a shape
        int maxConnectors = 3;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve all 1‑D connector IDs glued to the current shape
                        long[] gluedConnectorIds = shape.GluedShapes(GluedShapesFlags.GluedShapesAll1D, null, null);

                        // If the number of glued connectors reaches or exceeds the limit, disable further gluing
                        if (gluedConnectorIds != null && gluedConnectorIds.Length >= maxConnectors)
                        {
                            // Set the shape's glue type to disallow dynamic gluing
                            shape.Misc.GlueType.Value = GlueTypeValue.NoAllowDynamicGlue;

                            // Optionally, change the shape's line color to a light gray to indicate the state
                            shape.Line.LineColor.Value = "#C8C8C8";
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}