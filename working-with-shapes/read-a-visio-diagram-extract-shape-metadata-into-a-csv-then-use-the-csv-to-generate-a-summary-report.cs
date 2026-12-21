using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path for shape metadata
        string csvPath = "shapes.csv";
        // Output text file path for summary report
        string reportPath = "report.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the Visio diagram
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Extract shape metadata and write to CSV
        try
        {
            using (var writer = new StreamWriter(csvPath))
            {
                // Write CSV header
                writer.WriteLine("ShapeID,MasterName,Text");

                // Iterate through pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Shape ID
                        long shapeId = shape.ID;

                        // Master name (if any)
                        string masterName = shape.Master != null ? shape.Master.Name : string.Empty;

                        // Plain text of the shape
                        string text = shape.Text != null ? shape.Text.Value.Text : string.Empty;

                        // Escape commas in text fields
                        if (masterName.Contains(","))
                            masterName = $"\"{masterName}\"";
                        if (text.Contains(","))
                            text = $"\"{text}\"";

                        // Write CSV line
                        writer.WriteLine($"{shapeId},{masterName},{text}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV: {ex.Message}");
            return;
        }

        // Read CSV and generate summary report
        try
        {
            var records = new List<(long ShapeId, string MasterName, string Text)>();

            using (var reader = new StreamReader(csvPath))
            {
                // Skip header
                string? header = reader.ReadLine();

                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    // Simple split on commas (assuming no embedded commas after escaping)
                    var parts = line.Split(',');

                    if (parts.Length < 3)
                        continue; // malformed line

                    // Parse ShapeID
                    if (!long.TryParse(parts[0], out long shapeId))
                        continue;

                    string masterName = parts[1].Trim('\"');
                    string text = parts[2].Trim('\"');

                    records.Add((shapeId, masterName, text));
                }
            }

            // Compute summary statistics
            int totalShapes = records.Count;
            var masterGroups = records.GroupBy(r => r.MasterName)
                                      .Select(g => new { Master = g.Key, Count = g.Count() })
                                      .OrderByDescending(g => g.Count)
                                      .ToList();

            // Build report content
            var reportLines = new List<string>
            {
                $"Total shapes: {totalShapes}",
                $"Distinct master shapes: {masterGroups.Count}",
                "Master shape breakdown:"
            };

            foreach (var group in masterGroups)
            {
                string displayMaster = string.IsNullOrEmpty(group.Master) ? "(No Master)" : group.Master;
                reportLines.Add($"- {displayMaster}: {group.Count}");
            }

            // Write report to file
            File.WriteAllLines(reportPath, reportLines);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to generate report: {ex.Message}");
            return;
        }

        // Indicate successful completion
        Console.WriteLine("Shape metadata extraction and report generation completed successfully.");
    }
}