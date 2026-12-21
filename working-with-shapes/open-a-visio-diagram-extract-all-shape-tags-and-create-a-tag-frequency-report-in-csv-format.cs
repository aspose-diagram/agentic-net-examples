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
        // Output CSV report path
        string outputReportPath = "tag_report.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Dictionary to hold tag name frequencies
                Dictionary<string, int> tagFrequency = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape has custom properties (tags)
                        if (shape.Props == null)
                            continue;

                        // Iterate through each custom property (tag)
                        foreach (Prop prop in shape.Props)
                        {
                            string tagName = prop.Name ?? string.Empty;
                            if (string.IsNullOrEmpty(tagName))
                                continue;

                            // Increment frequency count
                            if (tagFrequency.ContainsKey(tagName))
                                tagFrequency[tagName]++;
                            else
                                tagFrequency[tagName] = 1;
                        }
                    }
                }

                // Write the frequency report to CSV
                using (StreamWriter writer = new StreamWriter(outputReportPath))
                {
                    // CSV header
                    writer.WriteLine("TagName,Count");

                    // Write each tag and its count
                    foreach (KeyValuePair<string, int> entry in tagFrequency)
                    {
                        // Escape commas in tag names if necessary
                        string escapedTag = entry.Key.Contains(",") ? $"\"{entry.Key.Replace("\"", "\"\"")}\"" : entry.Key;
                        writer.WriteLine($"{escapedTag},{entry.Value}");
                    }
                }

                Console.WriteLine($"Tag frequency report generated: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}