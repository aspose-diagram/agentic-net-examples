using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON file path
        string outputPath = "layers.json";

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

            // Dictionary to hold layer name and shape count
            Dictionary<string, int> layerShapeCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Build a map of layer index to layer name for the current page
                Dictionary<int, string> indexToName = new Dictionary<int, string>();
                foreach (Layer layer in page.PageSheet.Layers)
                {
                    // Ensure layer name is not null
                    string layerName = layer.Name?.Value ?? string.Empty;
                    int layerIx = layer.IX;
                    indexToName[layerIx] = layerName;

                    // Initialize count for this layer if not already present
                    if (!layerShapeCounts.ContainsKey(layerName))
                    {
                        layerShapeCounts[layerName] = 0;
                    }
                }

                // Iterate through each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Get the layer membership string (semicolon-separated list of layer indices)
                    string memberValue = shape.LayerMem?.LayerMember?.Value;
                    if (string.IsNullOrEmpty(memberValue))
                    {
                        continue; // Shape does not belong to any layer
                    }

                    // Split the membership string into individual indices
                    string[] indices = memberValue.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string idxStr in indices)
                    {
                        // Trim and parse the index
                        string trimmed = idxStr.Trim();
                        if (int.TryParse(trimmed, out int layerIndex))
                        {
                            // Find the layer name using the index map
                            if (indexToName.TryGetValue(layerIndex, out string layerName))
                            {
                                // Increment the count for the corresponding layer
                                if (layerShapeCounts.ContainsKey(layerName))
                                {
                                    layerShapeCounts[layerName]++;
                                }
                                else
                                {
                                    // Fallback in case the layer was not pre‑initialized
                                    layerShapeCounts[layerName] = 1;
                                }
                            }
                        }
                    }
                }
            }

            // Serialize the dictionary to formatted JSON
            string json = JsonSerializer.Serialize(layerShapeCounts, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}