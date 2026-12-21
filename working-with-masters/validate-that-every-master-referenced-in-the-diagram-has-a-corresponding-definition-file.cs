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
                // Collect names of masters referenced by shapes
                HashSet<string> referencedMasters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // If the shape uses a master, add its name to the set
                        if (shape.Master != null && !string.IsNullOrEmpty(shape.Master.Name))
                        {
                            referencedMasters.Add(shape.Master.Name);
                        }
                    }
                }

                // List to hold masters that are referenced but missing in the diagram
                List<string> missingMasters = new List<string>();

                // Validate each referenced master against the diagram's master collection
                foreach (string masterName in referencedMasters)
                {
                    // IsExist returns a bool; check for false
                    if (!diagram.Masters.IsExist(masterName))
                    {
                        missingMasters.Add(masterName);
                    }
                }

                // Output validation results
                if (missingMasters.Count == 0)
                {
                    Console.WriteLine("All referenced masters have corresponding definitions.");
                }
                else
                {
                    Console.Error.WriteLine("The following masters are referenced but missing definitions:");
                    foreach (string name in missingMasters)
                    {
                        Console.Error.WriteLine($"- {name}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any unexpected errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}