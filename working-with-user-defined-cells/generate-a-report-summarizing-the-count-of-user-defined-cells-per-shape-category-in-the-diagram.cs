using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Dictionary to hold category (master name) and total user-defined cell count
            Dictionary<string, int> categoryCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Determine shape category based on its master name; fallback to "Unknown"
                    string category = "Unknown";
                    if (shape.Master != null && !string.IsNullOrEmpty(shape.Master.NameU))
                    {
                        category = shape.Master.NameU;
                    }

                    // Count user-defined cells for the current shape
                    int userCellCount = shape.Users != null ? shape.Users.Count : 0;

                    // Aggregate counts per category
                    if (categoryCounts.ContainsKey(category))
                    {
                        categoryCounts[category] += userCellCount;
                    }
                    else
                    {
                        categoryCounts[category] = userCellCount;
                    }
                }
            }

            // Output the report
            Console.WriteLine("User-defined cells per shape category:");
            foreach (KeyValuePair<string, int> kvp in categoryCounts)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}