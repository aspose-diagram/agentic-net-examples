using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Build a map of layer names to their indices for quick lookup
                Dictionary<string, int> layerNameToIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (Layer layer in page.PageSheet.Layers)
                {
                    // Layer.Name.Value holds the layer's name
                    string layerName = layer.Name.Value ?? string.Empty;
                    int layerIndex = layer.IX;
                    if (!layerNameToIndex.ContainsKey(layerName))
                    {
                        layerNameToIndex.Add(layerName, layerIndex);
                    }
                }

                // Define which layer names correspond to which theme variants
                // Adjust these names as needed for your specific diagram
                const string layerAName = "Layer1";
                const string layerBName = "Layer2";

                // Retrieve the indices for the target layers (if they exist)
                int layerAIndex = layerNameToIndex.ContainsKey(layerAName) ? layerNameToIndex[layerAName] : -1;
                int layerBIndex = layerNameToIndex.ContainsKey(layerBName) ? layerNameToIndex[layerBName] : -1;

                // Process each shape on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Get the semicolon‑separated list of layer indices the shape belongs to
                    string layerMember = shape.LayerMem.LayerMember.Value ?? string.Empty;
                    string[] memberIndices = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                    // Determine theme variant based on layer membership
                    bool belongsToLayerA = false;
                    bool belongsToLayerB = false;

                    foreach (string idxStr in memberIndices)
                    {
                        if (int.TryParse(idxStr, out int idx))
                        {
                            if (idx == layerAIndex) belongsToLayerA = true;
                            if (idx == layerBIndex) belongsToLayerB = true;
                        }
                    }

                    // Apply a preset theme variant according to the layer
                    if (belongsToLayerA)
                    {
                        // Shapes on Layer1 get Variant1
                        shape.PresetTheme = PresetThemeValue.Bubble;
                        shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                    }
                    else if (belongsToLayerB)
                    {
                        // Shapes on Layer2 get Variant2
                        shape.PresetTheme = PresetThemeValue.Bubble;
                        shape.PresetThemeVariant = PresetThemeVariantValue.Variant2;
                    }
                    else
                    {
                        // Shapes on other layers get Variant3 (default)
                        shape.PresetTheme = PresetThemeValue.Bubble;
                        shape.PresetThemeVariant = PresetThemeVariantValue.Variant3;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}