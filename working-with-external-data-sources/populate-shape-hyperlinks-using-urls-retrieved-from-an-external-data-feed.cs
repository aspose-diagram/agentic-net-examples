using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing shapes to be updated.
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // CSV file that maps shape names to hyperlink URLs (format: ShapeName,URL).
        string csvPath = "data.csv";
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {csvPath}");
            return;
        }

        // Output Visio file with populated hyperlinks.
        string outputPath = "output.vsdx";

        // Load the external data feed into a dictionary.
        Dictionary<string, string> urlMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (string line in File.ReadAllLines(csvPath))
            {
                // Skip empty lines.
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Expected format: ShapeName,URL
                string[] parts = line.Split(new char[] { ',' }, 2);
                if (parts.Length == 2)
                {
                    string shapeName = parts[0].Trim();
                    string url = parts[1].Trim();
                    if (!urlMap.ContainsKey(shapeName))
                    {
                        urlMap.Add(shapeName, url);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading CSV file: {ex.Message}");
            return;
        }

        // Load the diagram, populate hyperlinks, and save the result.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes.
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape has a name and a matching URL entry.
                        if (shape != null && !string.IsNullOrWhiteSpace(shape.NameU) && urlMap.ContainsKey(shape.NameU))
                        {
                            // Create a new hyperlink instance.
                            Hyperlink link = new Hyperlink();
                            // Set the target address.
                            link.Address.Value = urlMap[shape.NameU];
                            // Open the link in the same window.
                            link.NewWindow.Value = BOOL.False;

                            // Add the hyperlink to the shape's collection.
                            shape.Hyperlinks.Add(link);
                        }
                    }
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}