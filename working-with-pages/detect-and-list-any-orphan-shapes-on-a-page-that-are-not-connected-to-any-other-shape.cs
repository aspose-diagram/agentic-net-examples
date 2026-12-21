using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Select the first page in the diagram
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }
            Page page = diagram.Pages[0];

            // Collect IDs of all shapes that participate in any connection
            HashSet<long> connectedShapeIds = new HashSet<long>();
            foreach (Connect conn in page.Connects)
            {
                // FromSheet and ToSheet refer to shape IDs involved in the connection
                connectedShapeIds.Add(conn.FromSheet);
                connectedShapeIds.Add(conn.ToSheet);
            }

            // Iterate through all shapes on the page and identify orphans
            foreach (Shape shape in page.Shapes)
            {
                // Skip logically deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // If the shape ID is not present in the connected IDs set, it is an orphan
                if (!connectedShapeIds.Contains(shape.ID))
                {
                    Console.WriteLine($"Orphan Shape - ID: {shape.ID}, Name: {shape.Name}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}