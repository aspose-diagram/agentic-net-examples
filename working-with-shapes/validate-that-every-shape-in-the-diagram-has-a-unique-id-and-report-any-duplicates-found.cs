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

        // Verify the input file exists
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
                // Track seen shape IDs and duplicates
                HashSet<long> seenIds = new HashSet<long>();
                List<long> duplicateIds = new List<long>();

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        long id = shape.ID;

                        // If the ID was already seen, record it as duplicate
                        if (!seenIds.Add(id))
                        {
                            duplicateIds.Add(id);
                        }
                    }
                }

                // Report results
                if (duplicateIds.Count > 0)
                {
                    Console.WriteLine("Duplicate shape IDs found:");
                    foreach (long dupId in duplicateIds)
                    {
                        Console.WriteLine($"- Shape ID: {dupId}");
                    }
                }
                else
                {
                    Console.WriteLine("No duplicate shape IDs found.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}