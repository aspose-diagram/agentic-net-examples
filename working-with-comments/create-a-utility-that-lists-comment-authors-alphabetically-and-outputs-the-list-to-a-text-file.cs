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
        // Output text file path
        string outputPath = "output.txt";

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
                // Collect reviewer (author) names from the document
                List<string> authorList = new List<string>();

                // Iterate through the Reviewer collection
                foreach (Reviewer reviewer in diagram.DocumentSheet.Reviewers)
                {
                    string name = reviewer.Name?.Value;
                    if (!string.IsNullOrWhiteSpace(name) && !authorList.Contains(name))
                    {
                        authorList.Add(name);
                    }
                }

                // Sort the author names alphabetically
                authorList.Sort(StringComparer.OrdinalIgnoreCase);

                // Write the sorted list to the output text file
                File.WriteAllLines(outputPath, authorList);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}