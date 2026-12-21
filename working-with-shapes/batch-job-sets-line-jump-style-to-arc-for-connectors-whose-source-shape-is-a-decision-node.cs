using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Process each connection on the page
                    foreach (Connect connect in page.Connects)
                    {
                        // Retrieve the connector shape (the shape that represents the line)
                        Shape connectorShape;
                        try
                        {
                            connectorShape = page.Shapes.GetShape(connect.ToSheet);
                        }
                        catch
                        {
                            // Skip if the connector shape cannot be retrieved
                            continue;
                        }

                        // Ensure the shape is a connector (1‑D) and not deleted
                        if (connectorShape == null || !connectorShape.OneD || connectorShape.Del == BOOL.True)
                            continue;

                        // Retrieve the source shape (the shape glued to the start of the connector)
                        Shape sourceShape;
                        try
                        {
                            sourceShape = page.Shapes.GetShape(connect.FromSheet);
                        }
                        catch
                        {
                            // Skip if the source shape cannot be retrieved
                            continue;
                        }

                        // Ensure the source shape is valid and not deleted
                        if (sourceShape == null || sourceShape.Del == BOOL.True)
                            continue;

                        // Identify decision nodes by their universal name
                        if (string.Equals(sourceShape.NameU, "Decision", StringComparison.OrdinalIgnoreCase))
                        {
                            // Set the line jump style of the connector to Arc
                            if (connectorShape.Layout != null)
                            {
                                connectorShape.Layout.ConLineJumpStyle.Value = ConLineJumpStyleValue.Arc;
                            }
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}