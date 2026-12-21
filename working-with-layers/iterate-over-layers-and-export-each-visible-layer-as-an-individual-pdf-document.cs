using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for PDFs
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                int pageIndex = 0;
                // Iterate through each page
                foreach (Page page in diagram.Pages)
                {
                    pageIndex++;

                    // Collect layers for the current page
                    List<Layer> layers = new List<Layer>();
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        layers.Add(layer);
                    }

                    // Process each visible layer
                    foreach (Layer layer in layers)
                    {
                        if (layer.Visible.Value != BOOL.True)
                            continue; // Skip non‑visible layers

                        // Store original visibility of all layers
                        Dictionary<Layer, BOOL> originalVis = new Dictionary<Layer, BOOL>();
                        foreach (Layer l in layers)
                        {
                            originalVis[l] = l.Visible.Value;
                            l.Visible.Value = BOOL.False;
                        }

                        // Make only the current layer visible
                        layer.Visible.Value = BOOL.True;

                        // Build a safe file name
                        string safeLayerName = layer.Name.Value;
                        foreach (char c in Path.GetInvalidFileNameChars())
                        {
                            safeLayerName = safeLayerName.Replace(c.ToString(), string.Empty);
                        }
                        safeLayerName = safeLayerName.Replace(' ', '_');

                        string outputPath = Path.Combine(outputFolder,
                            $"Page{pageIndex}_Layer{layer.IX}_{safeLayerName}.pdf");

                        // Export the diagram (with only this layer visible) to PDF
                        PdfSaveOptions pdfOptions = new PdfSaveOptions();
                        diagram.Save(outputPath, pdfOptions);

                        // Restore original visibility for all layers
                        foreach (var kvp in originalVis)
                        {
                            kvp.Key.Visible.Value = kvp.Value;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}