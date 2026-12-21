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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ID of the shape whose connectors should be detached
                long targetShapeId = 7; // adjust as needed

                // Iterate through pages to locate the target shape
                foreach (Page page in diagram.Pages)
                {
                    Shape targetShape = null;
                    try
                    {
                        targetShape = page.Shapes.GetShape(targetShapeId);
                    }
                    catch
                    {
                        // Shape not on this page; continue searching
                    }

                    if (targetShape == null)
                        continue;

                    // Disable dynamic gluing for the target shape
                    if (targetShape.Misc != null)
                    {
                        targetShape.Misc.GlueType.Value = GlueTypeValue.NoAllowDynamicGlue;
                    }

                    // Retrieve IDs of all 1‑D connectors glued to the shape
                    long[] gluedConnectorIds = targetShape.GluedShapes(GluedShapesFlags.GluedShapesAll1D, null, null);

                    // Detach (remove) each glued connector shape
                    foreach (long connId in gluedConnectorIds)
                    {
                        Shape connectorShape = null;
                        try
                        {
                            connectorShape = page.Shapes.GetShape(connId);
                        }
                        catch
                        {
                            // Connector not found; skip
                        }

                        if (connectorShape != null && connectorShape.OneD)
                        {
                            // Remove the connector from the page
                            page.Shapes.Remove(connectorShape);
                        }
                    }

                    // Shape processed; exit the loop
                    break;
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