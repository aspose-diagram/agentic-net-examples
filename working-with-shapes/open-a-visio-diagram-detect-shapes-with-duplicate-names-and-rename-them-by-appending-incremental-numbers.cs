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
            Diagram diagram = new Diagram(inputPath);

            // Dictionary to track name occurrences (case‑insensitive)
            Dictionary<string, int> nameCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    string originalName = shape.NameU ?? string.Empty;

                    // If the name has been seen before, rename with an incremental suffix
                    if (nameCounts.ContainsKey(originalName))
                    {
                        // Increment the counter for this base name
                        nameCounts[originalName]++;

                        // Create new unique name by appending the counter
                        string newName = originalName + nameCounts[originalName];

                        // Assign the new name to the shape
                        shape.NameU = newName;
                    }
                    else
                    {
                        // First occurrence of this name; start counting from 1
                        nameCounts[originalName] = 1;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}