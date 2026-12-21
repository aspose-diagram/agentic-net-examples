using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Dictionary to track layer names and the pages they appear on
                var layerOccurrences = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

                // Iterate each page in the diagram
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate each layer on the current page
                    foreach (Aspose.Diagram.Layer layer in page.PageSheet.Layers)
                    {
                        // Retrieve the layer name
                        string layerName = layer.Name.Value ?? string.Empty;

                        // Initialize list for this name if not present
                        if (!layerOccurrences.ContainsKey(layerName))
                        {
                            layerOccurrences[layerName] = new List<string>();
                        }

                        // Record the page name where this layer appears
                        layerOccurrences[layerName].Add(page.Name);
                    }
                }

                // Find duplicate layer names (appearing on more than one page)
                var duplicates = layerOccurrences
                    .Where(kvp => kvp.Value.Count > 1)
                    .ToList();

                // Report results
                if (duplicates.Count == 0)
                {
                    Console.WriteLine("No duplicate layer names found.");
                }
                else
                {
                    Console.WriteLine("Duplicate layer names detected:");
                    foreach (var dup in duplicates)
                    {
                        // Join page names with commas
                        string pages = string.Join(", ", dup.Value.Distinct());
                        Console.WriteLine($"- Layer name \"{dup.Key}\" appears on pages: {pages}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}