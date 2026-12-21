using System;
using System.IO;
using System.Collections.Generic;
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
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page (can be changed as needed)
                Page page = diagram.Pages[0];

                // Collect IDs of all connector (1‑D) shapes on the page
                List<long> connectorIds = new List<long>();
                foreach (Shape shape in page.Shapes)
                {
                    // Skip shapes already marked as deleted
                    if (shape.Del == BOOL.True)
                        continue;

                    // Identify connector shapes using the OneD boolean flag
                    if (shape.OneD)
                    {
                        connectorIds.Add(shape.ID);
                    }
                }

                // Mark each connector shape as deleted
                foreach (long id in connectorIds)
                {
                    Shape connector = page.Shapes.GetShape(id);
                    if (connector != null)
                    {
                        connector.Del = BOOL.True;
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