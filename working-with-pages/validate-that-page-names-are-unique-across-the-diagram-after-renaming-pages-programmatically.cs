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
        // Output Visio file path after renaming
        string outputPath = "output.vsdx";

        // Verify input file exists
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
                // Rename each page to a unique name (e.g., "Page_1", "Page_2", ...)
                int index = 1;
                foreach (Page page in diagram.Pages)
                {
                    // Assign a new name based on the index
                    page.Name = $"Page_{index}";
                    index++;
                }

                // Validate that all page names are unique
                HashSet<string> nameSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                bool duplicateFound = false;
                foreach (Page page in diagram.Pages)
                {
                    if (!nameSet.Add(page.Name))
                    {
                        // Duplicate name detected
                        Console.Error.WriteLine($"Duplicate page name found: {page.Name}");
                        duplicateFound = true;
                    }
                }

                if (duplicateFound)
                {
                    throw new Exception("Page name uniqueness validation failed.");
                }
                else
                {
                    Console.WriteLine("All page names are unique after renaming.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}