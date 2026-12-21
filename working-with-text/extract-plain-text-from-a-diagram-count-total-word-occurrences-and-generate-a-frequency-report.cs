using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output report file path
        string outputReportPath = "outputReport.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Dictionary to hold word frequencies (case‑insensitive)
        var wordCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve plain text from the shape
                    string text = shape.Text?.Value?.Text ?? string.Empty;

                    // Skip shapes without text
                    if (string.IsNullOrWhiteSpace(text))
                        continue;

                    // Remove any HTML tags that might be present
                    string cleaned = Regex.Replace(text, "<.*?>", string.Empty);

                    // Split text into words using non‑word characters as delimiters
                    string[] words = Regex.Split(cleaned, @"\W+");

                    foreach (string word in words)
                    {
                        if (string.IsNullOrWhiteSpace(word))
                            continue;

                        // Update frequency count
                        if (wordCounts.ContainsKey(word))
                            wordCounts[word]++;
                        else
                            wordCounts[word] = 1;
                    }
                }
            }

            // Build the frequency report (sorted by descending count)
            var reportLines = new List<string>();
            reportLines.Add("Word Frequency Report");
            reportLines.Add("=====================");
            foreach (var kvp in SortedWordCounts(wordCounts))
            {
                reportLines.Add($"{kvp.Key}: {kvp.Value}");
            }

            // Write the report to the output file
            File.WriteAllLines(outputReportPath, reportLines);
            Console.WriteLine($"Report generated: {outputReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper method to sort the dictionary by count descending, then word ascending
    private static IEnumerable<KeyValuePair<string, int>> SortedWordCounts(Dictionary<string, int> dict)
    {
        var list = new List<KeyValuePair<string, int>>(dict);
        list.Sort((a, b) =>
        {
            int cmp = b.Value.CompareTo(a.Value);
            return cmp != 0 ? cmp : string.Compare(a.Key, b.Key, StringComparison.OrdinalIgnoreCase);
        });
        return list;
    }
}