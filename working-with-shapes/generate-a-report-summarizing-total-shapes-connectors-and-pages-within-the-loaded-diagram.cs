using System;
using System.IO;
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
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Initialize counters
                int pageCount = diagram.Pages.Count;
                int totalShapes = 0;
                int totalConnectors = 0;

                // Iterate through each page
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Count all non-deleted shapes
                        totalShapes++;

                        // Count connectors (1-D shapes)
                        if (shape.OneD)
                        {
                            totalConnectors++;
                        }
                    }
                }

                // Output the summary report
                Console.WriteLine("Diagram Summary Report");
                Console.WriteLine("----------------------");
                Console.WriteLine($"Total Pages      : {pageCount}");
                Console.WriteLine($"Total Shapes     : {totalShapes}");
                Console.WriteLine($"Total Connectors : {totalConnectors}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}