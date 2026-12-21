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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // List to hold IDs of shapes whose master name is "Process"
                List<long> processShapeIds = new List<long>();

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape has a master and its name matches "Process"
                        if (shape.Master != null && shape.Master.Name == "Process")
                        {
                            processShapeIds.Add(shape.ID);
                        }
                    }
                }

                // Output the collected shape IDs
                Console.WriteLine($"Found {processShapeIds.Count} shape(s) with master \"Process\":");
                foreach (long id in processShapeIds)
                {
                    Console.WriteLine($"Shape ID: {id}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}