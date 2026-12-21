using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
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
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Get the layer membership string (e.g., "0;2")
                        string layerMember = shape.LayerMem.LayerMember.Value;
                        if (string.IsNullOrEmpty(layerMember))
                            continue;

                        // Split the membership string into individual layer indices
                        string[] indices = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string idxStr in indices)
                        {
                            if (!int.TryParse(idxStr, out int layerIndex))
                                continue;

                            // Find the corresponding Layer object by its IX value
                            Layer targetLayer = null;
                            foreach (Layer layer in page.PageSheet.Layers)
                            {
                                if (layer.IX == layerIndex)
                                {
                                    targetLayer = layer;
                                    break;
                                }
                            }

                            if (targetLayer == null)
                                continue;

                            // Determine the theme to apply based on the layer name
                            string layerName = targetLayer.Name.Value ?? string.Empty;
                            if (layerName.Equals("LayerA", StringComparison.OrdinalIgnoreCase))
                            {
                                // Apply Bubble preset theme with Variant1 to shapes on LayerA
                                shape.PresetTheme = PresetThemeValue.Bubble;
                                shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                            }
                            else if (layerName.Equals("LayerB", StringComparison.OrdinalIgnoreCase))
                            {
                                // Apply Bubble preset theme with Variant2 to shapes on LayerB
                                shape.PresetTheme = PresetThemeValue.Bubble;
                                shape.PresetThemeVariant = PresetThemeVariantValue.Variant2;
                            }
                            // Additional layer-to-theme mappings can be added here
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}