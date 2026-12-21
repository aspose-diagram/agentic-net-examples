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

        // Output report file path
        string outputReportPath = "outputReport.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare a list to hold per‑page font statistics
            List<Dictionary<string, int>> pageFontStats = new List<Dictionary<string, int>>();

            // Iterate over each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Dictionary to count fonts on the current page
                Dictionary<string, int> fontCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                // Iterate over each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Iterate over each character in the shape
                    for (int i = 0; i < shape.Chars.Count; i++)
                    {
                        Aspose.Diagram.Char ch = shape.Chars[i];
                        // Retrieve the font name; FontName is a Cell, its value holds the name
                        string fontName = ch.FontName?.Value;
                        if (!string.IsNullOrEmpty(fontName))
                        {
                            if (fontCounts.ContainsKey(fontName))
                                fontCounts[fontName]++;
                            else
                                fontCounts[fontName] = 1;
                        }
                    }
                }

                // Store the font count dictionary for this page
                pageFontStats.Add(fontCounts);
            }

            // Write the report to the output file
            using (StreamWriter writer = new StreamWriter(outputReportPath, false))
            {
                for (int pageIndex = 0; pageIndex < pageFontStats.Count; pageIndex++)
                {
                    writer.WriteLine($"Page {pageIndex + 1}:");
                    Dictionary<string, int> fontCounts = pageFontStats[pageIndex];
                    if (fontCounts.Count == 0)
                    {
                        writer.WriteLine("  (No fonts found)");
                    }
                    else
                    {
                        foreach (KeyValuePair<string, int> kvp in fontCounts)
                        {
                            writer.WriteLine($"  {kvp.Key}: {kvp.Value}");
                        }
                    }
                    writer.WriteLine(); // Blank line between pages
                }
            }

            Console.WriteLine($"Font usage report generated: {outputReportPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}