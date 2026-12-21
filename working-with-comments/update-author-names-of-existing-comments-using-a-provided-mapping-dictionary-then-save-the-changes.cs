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

        // Mapping of old author names to new author names
        var authorMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Alice", "Alice Smith" },
            { "Bob", "Robert Johnson" }
        };

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over reviewers (authors) and update names based on the mapping
                foreach (Reviewer reviewer in diagram.DocumentSheet.Reviewers)
                {
                    string currentName = reviewer.Name?.Value ?? string.Empty;
                    if (authorMap.TryGetValue(currentName, out string newName))
                    {
                        // Update the reviewer name
                        reviewer.Name.Value = newName;
                    }
                }

                // Save the updated diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}