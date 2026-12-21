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

        // Verify the input file exists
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
                // Iterate through each page in the diagram
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Prepare a dictionary to hold shape counts per layer index for the current page
                    Dictionary<int, int> layerShapeCounts = new Dictionary<int, int>();

                    // Initialize counts for all layers on the current page
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        layerShapeCounts[layer.IX] = 0;
                    }

                    // Count shapes belonging to each layer
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Get the semicolon‑separated list of layer indices for the shape
                        string layerMember = shape.LayerMem.LayerMember.Value;

                        if (string.IsNullOrWhiteSpace(layerMember))
                            continue;

                        string[] parts = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string part in parts)
                        {
                            if (int.TryParse(part.Trim(), out int layerIx))
                            {
                                if (layerShapeCounts.ContainsKey(layerIx))
                                    layerShapeCounts[layerIx]++;
                                else
                                    layerShapeCounts[layerIx] = 1; // In case the layer is not defined in the collection
                            }
                        }
                    }

                    // Output the summary for each layer on the current page
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        int shapeCount = layerShapeCounts.ContainsKey(layer.IX) ? layerShapeCounts[layer.IX] : 0;
                        string visibility = layer.Visible.Value == BOOL.True ? "Visible" : "Hidden";

                        Console.WriteLine($"Page {pageIndex + 1} - Layer: {layer.Name.Value}, Visibility: {visibility}, Shape Count: {shapeCount}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}