using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file path
        string inputPath = "input.vsdx";

        // Verify input file exists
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
                // HashSet to track unique page names (case-insensitive)
                var pageNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Iterate over each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve the page name (no .Value accessor)
                    string name = page.Name;

                    // Attempt to add the name to the set; if it already exists, a duplicate is found
                    if (!pageNames.Add(name))
                    {
                        // Duplicate page name detected – raise an exception
                        throw new Exception($"Duplicate page name found: {name}");
                    }
                }

                Console.WriteLine("All page names are unique.");
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}