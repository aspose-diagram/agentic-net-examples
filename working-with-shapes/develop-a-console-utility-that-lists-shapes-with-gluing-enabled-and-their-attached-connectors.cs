using System;
using System.IO;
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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                Console.WriteLine($"Page: {page.Name}");

                // Iterate through each shape on the page
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Determine if the shape participates in any glue connections
                    bool hasGluedConnectors = false;
                    var attachedConnectorIds = new System.Collections.Generic.List<long>();

                    foreach (Aspose.Diagram.Connect conn in page.Connects)
                    {
                        if (conn.FromSheet == shape.ID)
                        {
                            hasGluedConnectors = true;
                            attachedConnectorIds.Add(conn.ToSheet);
                        }
                        else if (conn.ToSheet == shape.ID)
                        {
                            hasGluedConnectors = true;
                            attachedConnectorIds.Add(conn.FromSheet);
                        }
                    }

                    // If the shape has gluing enabled (i.e., participates in any connection), list it
                    if (hasGluedConnectors)
                    {
                        Console.WriteLine($"  Shape ID: {shape.ID}, Name: {shape.Name}");

                        // List each attached connector shape
                        foreach (long connectorId in attachedConnectorIds)
                        {
                            // Retrieve the connector shape safely
                            Aspose.Diagram.Shape connectorShape = null;
                            try
                            {
                                connectorShape = page.Shapes.GetShape(connectorId);
                            }
                            catch
                            {
                                // If the connector shape cannot be retrieved, skip it
                                continue;
                            }

                            if (connectorShape != null && connectorShape.Del == BOOL.False)
                            {
                                Console.WriteLine($"    Connected Connector ID: {connectorShape.ID}, Name: {connectorShape.Name}");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}