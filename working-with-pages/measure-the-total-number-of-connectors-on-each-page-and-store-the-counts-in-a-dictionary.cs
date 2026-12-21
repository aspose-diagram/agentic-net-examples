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

        // Dictionary to hold connector counts per page (key: page ID, value: connector count)
        Dictionary<long, int> connectorCounts = new Dictionary<long, int>();

        try
        {
            // Load the Visio diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    int count = 0;

                    // Count shapes that are connectors (OneD returns a native bool)
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.OneD)
                        {
                            count++;
                        }
                    }

                    // Store the count using the page's unique ID
                    connectorCounts[page.ID] = count;
                }
            }

            // Output the results
            foreach (KeyValuePair<long, int> kvp in connectorCounts)
            {
                Console.WriteLine($"Page ID {kvp.Key}: {kvp.Value} connector(s)");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}