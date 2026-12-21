using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file
        string inputPath = "input.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Identifier and name to locate the connector (adjust as needed)
        long connectorId = 12345;               // Example ID
        string connectorName = "MyConnector";   // Example NameU

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                Shape foundConnector = null;

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape is a connector (1‑D shape)
                        if (!shape.OneD)
                            continue;

                        // Match by ID or by NameU (case‑insensitive)
                        if (shape.ID == connectorId ||
                            string.Equals(shape.NameU, connectorName, StringComparison.OrdinalIgnoreCase))
                        {
                            foundConnector = shape;
                            break;
                        }
                    }

                    if (foundConnector != null)
                        break;
                }

                // Output the result
                if (foundConnector != null)
                {
                    Console.WriteLine($"Connector found: ID = {foundConnector.ID}, NameU = {foundConnector.NameU}");
                }
                else
                {
                    Console.WriteLine("Connector not found with the specified ID or name.");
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