using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input stencil file path
        string inputPath = "stencil.vssx";
        // Output cleaned stencil file path
        string outputPath = "output.vssx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the stencil diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect names of masters that are actually used by shapes on any page
                HashSet<string> usedMasterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Iterate through all pages and their shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // If the shape references a master, add its name to the set
                        if (shape.Master != null && !string.IsNullOrEmpty(shape.Master.Name))
                        {
                            usedMasterNames.Add(shape.Master.Name);
                        }
                    }
                }

                // Copy masters to a temporary list to avoid modifying the collection during enumeration
                List<Master> allMasters = new List<Master>();
                foreach (Master master in diagram.Masters)
                {
                    allMasters.Add(master);
                }

                // Remove masters that are not referenced by any shape
                foreach (Master master in allMasters)
                {
                    if (!usedMasterNames.Contains(master.Name))
                    {
                        diagram.Masters.Remove(master);
                    }
                }

                // Save the cleaned stencil
                diagram.Save(outputPath, SaveFileFormat.Vssx);
                Console.WriteLine($"Cleaned stencil saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing stencil: {ex.Message}");
        }
    }
}